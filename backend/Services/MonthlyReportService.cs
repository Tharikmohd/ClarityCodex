
using Claritycodex.DTOs.Auth;
using Claritycodex.DTOs.MonthlyReport;
using Claritycodex.Interfaces.Repositories;
using Claritycodex.Interfaces.Services;
using Claritycodex.Models;
using Claritycodex.Templates;
using System.Globalization;

namespace Claritycodex.Services
{
    public class MonthlyReportService : IMonthlyReportService
    {
        private readonly IMonthlyReportRepository reportRepo;
        private readonly IStudentRepository studentRepo;
        private readonly IAttendanceRepository attendanceRepo;
        private readonly ITestResultRepository testResultRepo;
        private readonly IFeeRepository feeRepo;
        private readonly IFeePaymentRepository feePaymentRepo;
        private readonly ITeacherRemarkRepository remarkRepo;
        private readonly INotificationService notificationService;

        public MonthlyReportService(IMonthlyReportRepository rrepo,IStudentRepository srepo,IAttendanceRepository arepo,
                                           ITestResultRepository trepo,IFeeRepository frepo,IFeePaymentRepository fprepo,
                                     ITeacherRemarkRepository trrepo,INotificationService nservice)
        {
            reportRepo = rrepo;
            studentRepo = srepo;
            attendanceRepo = arepo;
            testResultRepo = trepo;
            feeRepo = frepo;
            feePaymentRepo = fprepo;
            remarkRepo = trrepo;
            notificationService = nservice;
        }

        // 1. Publish or republish monthly report
        public async Task<AuthResponseDto> PublishMonthlyReportAsync(int userId,MonthlyReportPublishDto dto)
        {
            var student = await studentRepo.GetStudentWithParentsByIdAsync(dto.StudentId);

            if (student == null || !student.IsActive)
            {
                return new AuthResponseDto
                {
                    success = false,
                    message = "Active student not found"
                };
            }

            var report = await reportRepo.GetByStudentAndMonthAsync(dto.StudentId,dto.Month,dto.Year);

            if (report == null)
            {
                report = new MonthlyReport
                {
                    StudentId = dto.StudentId,
                    Month = dto.Month,
                    Year = dto.Year,
                    PublishedBy = userId,
                    PublishedAt = DateTime.Now,
                    IsPublished = true
                };

                await reportRepo.AddAsync(report);
            }
            else
            {
                report.PublishedBy = userId;
                report.PublishedAt = DateTime.Now;
                report.IsPublished = true;

                await reportRepo.UpdateAsync(report);
            }

            string monthName = CultureInfo.CurrentCulture
                .DateTimeFormat.GetMonthName(dto.Month);

            foreach (var parentStudent in student.ParentStudents)
            {
                var parent = parentStudent.Parent;

                if (parent == null ||
                    !parent.IsActive ||
                    parent.User == null ||
                    !parent.User.IsActive)
                {
                    continue;
                }

                string[] parameters =
                    WhatsAppNotificationTemplates.MonthlyReportReady
                    .GetParameters(student.Name, monthName);

                await notificationService.CreateAsync(
                    parent.UserId,
                    "Monthly Report Published",
                    $"The {monthName} {dto.Year} monthly report for {student.Name} is now published.",
                    "MonthlyReport",
                    WhatsAppNotificationTemplates.MonthlyReportReady.Name,
                    WhatsAppNotificationTemplates.LanguageCode,
                    parameters,
                    $"MonthlyReport:{report.Id}:User:{parent.UserId}");
            }

            return new AuthResponseDto
            {
                success = true,
                message = "Monthly report published successfully"
            };
        }

        // 2. Get individual monthly report
        public async Task<MonthlyReportDto?> GetMonthlyReportAsync(int userId,string role,int studentId,int month,int year)
        {
            if (month < 1 || month > 12 ||
                year < 2020 || year > 2100)
            {
                return null;
            }

            Student? student = null;

            if (role == "admin")
            {
                student = await studentRepo.GetByStudentid(studentId);
            }
            else if (role == "staff")
            {
                student = await studentRepo.GetStudentByIdForStaffAsync(
                    studentId, userId);
            }
            else if (role == "Parent")
            {
                student = await studentRepo.GetStudentByIdForParentAsync(
                    studentId, userId);
            }

            if (student == null || !student.IsActive)
                return null;

            var report = await reportRepo.GetByStudentAndMonthAsync(
                studentId, month, year);

            if (report == null || !report.IsPublished)
                return null;

            return await BuildMonthlyReportDtoAsync(student, report);
        }

        // 3. Get filtered monthly reports
        public async Task<List<MonthlyReportDto>> GetMonthlyReportsAsync(int userId,string role,string? className,int month,int year)
        {
            if (month < 1 || month > 12 ||
                year < 2020 || year > 2100)
            {
                return new List<MonthlyReportDto>();
            }

            var reports = await reportRepo.GetAllAsync();

            reports = reports
                .Where(r =>
                    r.IsPublished &&
                    r.Month == month &&
                    r.Year == year &&
                    r.Student != null &&
                    r.Student.IsActive &&
                    (string.IsNullOrWhiteSpace(className) ||
                     r.Student.Class == className))
                .ToList();

            var result = new List<MonthlyReportDto>();

            foreach (var report in reports)
            {
                Student? student = null;

                if (role == "admin")
                {
                    student = await studentRepo.GetByStudentid(report.StudentId);
                }
                else if (role == "staff")
                {
                    student = await studentRepo.GetStudentByIdForStaffAsync(report.StudentId, userId);
                }
                else if (role == "Parent")
                {
                    student = await studentRepo.GetStudentByIdForParentAsync(report.StudentId, userId);
                }

                if (student == null || !student.IsActive)
                    continue;

                var reportDto = await BuildMonthlyReportDtoAsync(student, report);

                result.Add(reportDto);
            }

            return result;
        }

        // 4. Build the complete monthly report
        private async Task<MonthlyReportDto> BuildMonthlyReportDtoAsync(Student student,MonthlyReport report)
        {
            // Attendance
            var attendanceRecords = await attendanceRepo.GetAttendanceByStudentAndMonthAsync(
                    student.Id,
                    report.Month,
                    report.Year);

            int present = attendanceRecords.Count(a =>
                a.Status.ToString() == "Present");

            int absent = attendanceRecords.Count(a =>
                a.Status.ToString() == "Absent");

            int absentExcused = attendanceRecords.Count(a =>
                a.Status.ToString() == "Absent_Excused");

            int late = attendanceRecords.Count(a =>
                a.Status.ToString() == "Late");

            int leave = attendanceRecords.Count(a =>
                a.Status.ToString() == "Leave");

            int holiday = attendanceRecords.Count(a =>
                a.Status.ToString() == "Holiday");

            int attendanceWorkingDays =
                present + absent + absentExcused + late;

            double attendancePercentage =
                attendanceWorkingDays == 0
                ? 0
                : Math.Round(
                    (double)(present + late) /
                    attendanceWorkingDays * 100, 2);

            var attendanceDto = new MonthlyAttendanceDto
            {
                TotalDays = attendanceRecords.Count,
                Present = present,
                Absent = absent,
                AbsentExcused = absentExcused,
                Late = late,
                Leave = leave,
                Holiday = holiday,
                AttendancePercentage = attendancePercentage
            };

            // Test performance
            var testRecords =
                await testResultRepo.GetByStudentAndMonthAsync(
                    student.Id,
                    report.Month,
                    report.Year);

            var testDtos = testRecords.Select(t =>
                new MonthlyTestResultDto
                {
                    TestName = t.Test.TestName,
                    Subject = t.Test.Subject,
                    TestDate = t.Test.TestDate,
                    ObtainedMarks = t.Marks,
                    MaximumMarks = t.Test.MaxMarks,
                    Percentage = t.Test.MaxMarks <= 0
                        ? 0
                        : Math.Round(
                            t.Marks / t.Test.MaxMarks * 100, 2),
                    Grade = t.Grade.ToString()
                }).ToList();

            // Fee summary
            var fees = await feeRepo.GetFeesByStudentAndMonthAsync(
                student.Id,
                report.Month,
                report.Year);

            decimal totalFees = fees.Sum(f => f.Amount);

            decimal totalPaid = 0;

            foreach (var fee in fees)
            {
                totalPaid +=
                    await feePaymentRepo.GetTotalPaidByFeeIdAsync(fee.Id);
            }

            decimal pendingAmount = totalFees - totalPaid;

            // Teacher remarks
            var remarks =
                await remarkRepo.GetByStudentAndMonthAsync(
                    student.Id,
                    report.Month,
                    report.Year);

            return new MonthlyReportDto
            {
                Id = report.Id,
                StudentId = student.Id,
                StudentCode = student.StudentCode,
                StudentName = student.Name,
                Class = student.Class,
                Month = report.Month,
                Year = report.Year,
                IsPublished = report.IsPublished,
                PublishedAt = report.PublishedAt,

                Attendance = attendanceDto,
                TestResults = testDtos,

                TotalFees = totalFees,
                TotalPaid = totalPaid,
                PendingAmount = pendingAmount,

                TeacherRemarks = remarks
                    .Select(r => r.Remark).ToList()
            };
        }
    }
}