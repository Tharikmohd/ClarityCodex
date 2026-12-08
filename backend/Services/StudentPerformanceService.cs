
using Claritycodex.DTOs;
using Claritycodex.DTOs.StudentPerformance;
using Claritycodex.DTOs.Test;
using Claritycodex.Interfaces.Repositories;
using Claritycodex.Interfaces.Services;

namespace Claritycodex.Services
{
    public class StudentPerformanceService : IStudentPerformanceService
    {
        private readonly IStudentPerformanceRepository studentrepo;

        public StudentPerformanceService(
            IStudentPerformanceRepository performrepo)
        {
            studentrepo = performrepo;
        }

        public async Task<StudentPerformanceDto?> GetStudentPerformanceAsync(
            int userid, string studentcode)
        {
            // 1. Validate parent-child relationship
            var islinked = await studentrepo.IsStudentLinkedToParentAsync(userid, studentcode);

            if (!islinked)
                return null;

            // 2. Get student test results
            var performance = await studentrepo.GetResultsByStudentCodeAsync(studentcode);

            // 3. Check whether results exist
            if (performance.Count == 0)
                return null;

            // 4. Overall performance calculations
            var totalTests = performance.Count;

            var totalMarks = performance.Sum(a => a.Marks);

            var maxMarks = performance.Sum(a => a.Test.MaxMarks);

            var percentage = maxMarks > 0
                ? (totalMarks / maxMarks) * 100
                : 0;

            // 5. Subject-wise performance
            var subjects = performance
                .GroupBy(a => a.Test.Subject)
                .Select(g =>
                {
                    var subjectMarks = g.Sum(a => a.Marks);

                    var subjectMaxMarks = g.Sum(a => a.Test.MaxMarks);

                    return new SubjectPerformanceDto
                    {
                        Subject = g.Key,
                        TotalTests = g.Count(),
                        TotalMarksObtained = subjectMarks,
                        TotalMaxMarks = subjectMaxMarks,

                        Percentage = subjectMaxMarks > 0
                            ? Math.Round(
                                (subjectMarks / subjectMaxMarks) * 100, 2)
                            : 0
                    };
                })
                .ToList();

            // 6. Individual test history
            var history = performance
                .OrderByDescending(a => a.Test.TestDate)
                .Select(a => new TestHistoryDto
                {
                    Id = a.Id,
                    TestCode = a.Test.TestCode,
                    TestName = a.Test.TestName,
                    Subject = a.Test.Subject,
                    TestDate = a.Test.TestDate,
                    Marks = a.Marks,
                    MaxMarks = a.Test.MaxMarks,
                    Grade = a.Grade.ToString()
                })
                .ToList();

            // 7. Final student performance report
            var report = new StudentPerformanceDto
            {
                StudentCode = performance[0].Student.StudentCode,
                StudentName = performance[0].Student.Name,

                TotalTests = totalTests,
                TotalMarksObtained = totalMarks,
                TotalMaxMarks = maxMarks,
                OverallPercentage = Math.Round(percentage, 2),

                Subjects = subjects,
                TestHistory = history
            };

            return report;
        }
    }
}
