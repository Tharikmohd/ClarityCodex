
using Claritycodex.DTOs.Auth;
using Claritycodex.DTOs.TestResults;
using Claritycodex.Enums;
using Claritycodex.Interfaces.Repositories;
using Claritycodex.Interfaces.Services;
using Claritycodex.Models;
using Claritycodex.Templates;

namespace Claritycodex.Services
{
    public class TestResultService : ITestResultService
    {
        private readonly ITestResultRepository testresult;
        private readonly IStudentRepository studrepo;
        private readonly ITestRepository testrepo;
        private readonly INotificationService notificationService;

        public TestResultService(ITestRepository repo,ITestResultRepository testresultrepo,IStudentRepository stdrepo, INotificationService notservice)
        {
            testresult = testresultrepo;
            studrepo = stdrepo;
            testrepo = repo;
            notificationService = notservice;
        }

        // Add Test Result
        public async Task<AuthResponseDto> AddResultAsync(
            TestResultCreateDto dto)
        {
            var student = await studrepo.GetByStudentcodeAsync(dto.StudentCode);

            if (student == null)
            {
                return new AuthResponseDto
                {
                    success = false,
                    message = "Student not found"
                };
            }

            var test = await testrepo.GetTestByCodeAsync(dto.TestCode);

            if (test == null)
            {
                return new AuthResponseDto
                {
                    success = false,
                    message = "Test not found"
                };
            }

            if (test.MaxMarks <= 0)
            {
                return new AuthResponseDto
                {
                    success = false,
                    message = "Invalid maximum marks for this test"
                };
            }

            if (dto.Marks < 0 || dto.Marks > test.MaxMarks)
            {
                return new AuthResponseDto
                {
                    success = false,
                    message = "Marks must be between 0 and maximum marks"
                };
            }

            var exists = await testresult.ExistsAsync(
                student.Id, test.Id);

            if (exists)
            {
                return new AuthResponseDto
                {
                    success = false,
                    message = "Student result already exists for this test"
                };
            }

            double percentage = (dto.Marks / test.MaxMarks) * 100;

            var testr = new TestResults
            {
                StudentId = student.Id,
                TestId = test.Id,
                Marks = dto.Marks,
                Grade = CalculateGrade(percentage)
            };

            await testresult.AddAsync(testr);

            foreach (var parentStudent in student.ParentStudents)
            {
                var parent = parentStudent.Parent;

                if (parent == null || !parent.IsActive)
                    continue;

                string title = "Test Marks Published";

                string message =
                    $"Test marks published for {student.Name}: {test.TestName} " +
                    $"({test.Subject}) - {dto.Marks} out of {test.MaxMarks}.";

                string[] parameters =
                    WhatsAppNotificationTemplates.MarksPublished.GetParameters(
                        parent.FullName,
                        student.Name,
                        test.Subject,
                        test.TestName,
                        dto.Marks.ToString(),
                        test.MaxMarks.ToString());

                await notificationService.CreateAsync(
                        parent.UserId,
                        title,
                        message,
                        "TestResult",
                        WhatsAppNotificationTemplates.MarksPublished.Name,
                        WhatsAppNotificationTemplates.LanguageCode,
                        parameters,
                        $"TestResult:{testr.Id}:User:{parent.UserId}");
            }

            return new AuthResponseDto
            {
                success = true,
                message = "Test marks added successfully"
            };
        }

        // Get All Test Results
        public async Task<List<TestResultDto>> GetAllResultsAsync()
        {
            var results = await testresult.GetAllAsync();

            return results.Select(tr => new TestResultDto
            {
                StudentCode = tr.Student.StudentCode,
                StudentName = tr.Student.Name,

                TestCode = tr.Test.TestCode,
                TestName = tr.Test.TestName,
                Subject = tr.Test.Subject,

                Marks = tr.Marks,
                MaxMarks = tr.Test.MaxMarks,
                Grade = tr.Grade.ToString()

            }).ToList();
        }

        // Get Test Result By ID
        public async Task<TestResultDto?> GetResultByIdAsync(int id)
        {
            var result = await testresult.GetByIdAsync(id);

            if (result == null)
                return null;

            return new TestResultDto
            {
                StudentCode = result.Student.StudentCode,
                StudentName = result.Student.Name,

                TestCode = result.Test.TestCode,
                TestName = result.Test.TestName,
                Subject = result.Test.Subject,

                Marks = result.Marks,
                MaxMarks = result.Test.MaxMarks,
                Grade = result.Grade.ToString()
            };
        }

        // Get Results By Student Code
        public async Task<List<TestResultDto>> GetResultsByStudentCodeAsync(
            string studentcode)
        {
            var results = await testresult.GetByStudentCodeAsync(
                studentcode);

            return results.Select(tr => new TestResultDto
            {
                StudentCode = tr.Student.StudentCode,
                StudentName = tr.Student.Name,

                TestCode = tr.Test.TestCode,
                TestName = tr.Test.TestName,
                Subject = tr.Test.Subject,

                Marks = tr.Marks,
                MaxMarks = tr.Test.MaxMarks,
                Grade = tr.Grade.ToString()

            }).ToList();
        }

        // Get Results By Test Code
        public async Task<List<TestResultDto>> GetResultsByTestCodeAsync(
            string testcode)
        {
            var results = await testresult.GetByTestCodeAsync(testcode);

            return results.Select(tr => new TestResultDto
            {
                StudentCode = tr.Student.StudentCode,
                StudentName = tr.Student.Name,

                TestCode = tr.Test.TestCode,
                TestName = tr.Test.TestName,
                Subject = tr.Test.Subject,

                Marks = tr.Marks,
                MaxMarks = tr.Test.MaxMarks,
                Grade = tr.Grade.ToString()

            }).ToList();
        }

        // Update Test Result
        public async Task<AuthResponseDto> UpdateResultAsync(
            int id, TestResultCreateDto dto)
        {
            var result = await testresult.GetByIdAsync(id);

            if (result == null)
            {
                return new AuthResponseDto
                {
                    success = false,
                    message = "Test result not found"
                };
            }

            var student = await studrepo.GetByStudentcodeAsync(
                dto.StudentCode);

            if (student == null)
            {
                return new AuthResponseDto
                {
                    success = false,
                    message = "Student not found"
                };
            }

            var test = await testrepo.GetTestByCodeAsync(dto.TestCode);

            if (test == null)
            {
                return new AuthResponseDto
                {
                    success = false,
                    message = "Test not found"
                };
            }

            if (test.MaxMarks <= 0)
            {
                return new AuthResponseDto
                {
                    success = false,
                    message = "Invalid maximum marks"
                };
            }

            if (dto.Marks < 0 || dto.Marks > test.MaxMarks)
            {
                return new AuthResponseDto
                {
                    success = false,
                    message = "Marks must be between 0 and maximum marks"
                };
            }

            var exists = await testresult.ExistsAsync(
                student.Id, test.Id);

            if (exists &&
                (result.StudentId != student.Id ||
                 result.TestId != test.Id))
            {
                return new AuthResponseDto
                {
                    success = false,
                    message = "Student result already exists for this test"
                };
            }

            double percentage = (dto.Marks / test.MaxMarks) * 100;

            result.StudentId = student.Id;
            result.TestId = test.Id;
            result.Marks = dto.Marks;
            result.Grade = CalculateGrade(percentage);

            await testresult.UpdateAsync(result);

            return new AuthResponseDto
            {
                success = true,
                message = "Test result updated successfully"
            };
        }

        // Delete Test Result
        public async Task<AuthResponseDto> DeleteResultAsync(int id)
        {
            var result = await testresult.GetByIdAsync(id);

            if (result == null)
            {
                return new AuthResponseDto
                {
                    success = false,
                    message = "Test result not found"
                };
            }

            await testresult.DeleteAsync(result);

            return new AuthResponseDto
            {
                success = true,
                message = "Test result deleted successfully"
            };
        }

        // Calculate Grade
        private Grade CalculateGrade(double percentage)
        {
            if (percentage >= 90)
                return Grade.APlus;

            if (percentage >= 80)
                return Grade.A;

            if (percentage >= 70)
                return Grade.BPlus;

            if (percentage >= 60)
                return Grade.B;

            if (percentage >= 50)
                return Grade.C;

            if (percentage >= 35)
                return Grade.D;

            return Grade.Fail;
        }

        public async Task<List<TestResultDto>> GetResultsByParentUserIdAsync(int userid)
        {
             
            var result = await testresult.GetResultsByParentUserIdAsync(userid);

            return result.Select(tr => new TestResultDto
            {
                StudentCode = tr.Student.StudentCode,
                StudentName = tr.Student.Name,

                TestCode = tr.Test.TestCode,
                TestName = tr.Test.TestName,
                Subject = tr.Test.Subject,

                Marks = tr.Marks,
                MaxMarks = tr.Test.MaxMarks,
                Grade = tr.Grade.ToString()
            }).ToList();
        }
    }
}
