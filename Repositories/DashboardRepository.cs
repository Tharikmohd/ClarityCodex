using Claritycodex.Data;
using Claritycodex.DTOs.Dashboard;
using Claritycodex.Enums;
using Claritycodex.Interfaces.Repositories;
using Claritycodex.Models;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace Claritycodex.Repositories
{
    public class DashboardRepository : IDashboardRepository
    {
        private readonly AppDbContext appdb;
        
        public DashboardRepository(AppDbContext dbContext)
        {
            appdb = dbContext;
        }
        public async Task<int> GetAdmincountAsync()
        {
            return await appdb.user.CountAsync(u => u.role == "admin");
        }

        public async Task<int> GetAllUsercountAsync()
        {
            return await appdb.user.CountAsync();
        }

        public async Task<int> GetStaffcountAsync()
        {
            return await appdb.user.CountAsync(u => u.role == "staff");
        }

        public async Task<int> GetStudentcountAsync()
        {
            return await appdb.student.CountAsync();
        }

       public async Task<Parent?> GetParentByUserIdAsync(int userId)
        {
            return await appdb.parent.FirstOrDefaultAsync(u => u.UserId == userId);
        }

        public async Task<List<Student>> GetStudentsByParentIdAsync(int parentId)
        {
            return await appdb.parentstudent.Where(ps => ps.ParentId == parentId).Select(ps => ps.Student).ToListAsync();
        }

        public async Task<int> GetActiveStudentCountAsync()
        {
            return await appdb.student.CountAsync(s => s.IsActive);
        }

        public async Task<decimal> GetTotalCollectionAsync()
        {
            return await appdb.feepayment.Where(fp => !fp.IsCancelled).SumAsync(fp => (decimal?)fp.PaidAmount) ?? 0;
        }

        public async Task<decimal> GetPendingFeesAsync()
        {
            var pendingFees = await appdb.fee
                .Select(f => new
                {
                    Balance = f.Amount - (
                        appdb.feepayment
                            .Where(fp => fp.FeeId == f.Id && !fp.IsCancelled)
                            .Sum(fp => (decimal?)fp.PaidAmount) ?? 0
                    )
                })
                .Where(f => f.Balance > 0)
                .SumAsync(f => (decimal?)f.Balance) ?? 0;

            return pendingFees;
        }

        public async Task<decimal> GetOverdueFeesAsync()
        {
            var today = DateOnly.FromDateTime(DateTime.Today);

            var overdueFees = await appdb.fee
                .Where(f => f.DueDate < today)
                .Select(f => f.Amount - (
                    appdb.feepayment
                        .Where(fp => fp.FeeId == f.Id && !fp.IsCancelled)
                        .Sum(fp => (decimal?)fp.PaidAmount) ?? 0
                ))
                .Where(balance => balance > 0)
                .SumAsync(balance => (decimal?)balance) ?? 0;

            return overdueFees;
        }

        public async Task<decimal> GetTotalExpensesAsync()
        {
            return await appdb.expense.SumAsync(e => (decimal?)e.Amount) ?? 0;
        }

        public async Task<List<MonthlyFinancialDto>> GetMonthlyFinancialReportAsync(int year)
        {
            var collections = await appdb.feepayment
                .Where(fp => !fp.IsCancelled && fp.PaymentDate.Year == year)
                .GroupBy(fp => fp.PaymentDate.Month)
                .Select(g => new
                {
                    Month = g.Key,
                    Total = g.Sum(fp => fp.PaidAmount)
                })
                .ToDictionaryAsync(x => x.Month, x => x.Total);

            var expenses = await appdb.expense
                .Where(e => e.ExpenseDate.Year == year)
                .GroupBy(e => e.ExpenseDate.Month)
                .Select(g => new
                {
                    Month = g.Key,
                    Total = g.Sum(e => e.Amount)
                })
                .ToDictionaryAsync(x => x.Month, x => x.Total);

            var report = Enumerable.Range(1, 12)
                .Select(month =>
                {
                    var collection = collections.GetValueOrDefault(month, 0);
                    var expense = expenses.GetValueOrDefault(month, 0);

                    return new MonthlyFinancialDto
                    {
                        Month = CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(month),
                        TotalCollection = collection,
                        TotalExpenses = expense,
                        NetIncome = collection - expense
                    };
                })
                .ToList();

            return report;
        }

        public async Task<List<RecentFeePaymentDto>> GetRecentFeePaymentsAsync()
        {
            var payments = await appdb.feepayment
                .Where(fp => !fp.IsCancelled)
                .OrderByDescending(fp => fp.PaymentDate)
                .Take(10)
                .Select(fp => new RecentFeePaymentDto
                {
                    StudentName = fp.Fee.Student.Name,
                    StudentCode = fp.Fee.Student.StudentCode,
                    FeeTitle = fp.Fee.FeeTitle,
                    PaidAmount = fp.PaidAmount,
                    PaymentDate = fp.PaymentDate,
                    PaymentMethod = fp.PaymentMethod
                })
                .ToListAsync();

            return payments;
        }

        public async Task<List<StudentOutstandingFeeDto>> GetStudentOutstandingFeesAsync()
        {
            var report = await appdb.student
                .Select(s => new StudentOutstandingFeeDto
                {
                    StudentName = s.Name,
                    StudentCode = s.StudentCode,

                    TotalFees = appdb.fee
                        .Where(f => f.StudentId == s.Id)
                        .Sum(f => (decimal?)f.Amount) ?? 0,

                    TotalPaid = appdb.feepayment
                        .Where(fp => fp.Fee.StudentId == s.Id && !fp.IsCancelled)
                        .Sum(fp => (decimal?)fp.PaidAmount) ?? 0
                })
                .ToListAsync();

            return report
                .Select(s => new StudentOutstandingFeeDto
                {
                    StudentName = s.StudentName,
                    StudentCode = s.StudentCode,
                    TotalFees = s.TotalFees,
                    TotalPaid = s.TotalPaid,
                    PendingAmount = s.TotalFees - s.TotalPaid
                })
                .Where(s => s.PendingAmount > 0)
                .ToList();
        }

        public async Task<List<RecentExpenseDto>> GetRecentExpensesAsync()
        {
            var expenses = await appdb.expense
                .OrderByDescending(e => e.ExpenseDate)
                .ThenByDescending(e => e.CreatedAt)
                .Take(10)
                .Select(e => new RecentExpenseDto
                {
                    ExpenseTitle = e.ExpenseTitle,
                    Category = e.Category,
                    Amount = e.Amount,
                    ExpenseDate = e.ExpenseDate,
                    PaymentMethod = e.PaymentMethod
                })
                .ToListAsync();

            return expenses;
        }

        public async Task<int> GetInactiveStudentCountAsync()
        {
            return await appdb.student.CountAsync(s => !s.IsActive);
        }

        public async Task<int> GetNewAdmissionsThisMonthAsync()
        {
            var today = DateOnly.FromDateTime(DateTime.Today);

            var startDate = new DateOnly(today.Year, today.Month, 1);
            var endDate = startDate.AddMonths(1);

            return await appdb.student.CountAsync(s =>
                s.Admissiondate >= startDate &&
                s.Admissiondate < endDate);
        }

        public async Task<AttendanceStatisticsDto> GetAttendanceStatisticsAsync(DateOnly date)
        {
            var attendance = appdb.attendance
                .Where(a => a.Date == date);

            var totalPresent = await attendance.CountAsync(
                a => a.Status == AttendanceStatus.Present);

            var totalAbsent = await attendance.CountAsync(
                a => a.Status == AttendanceStatus.Absent);

            var totalLate = await attendance.CountAsync(
                a => a.Status == AttendanceStatus.Late);

            var totalLeave = await attendance.CountAsync(
                a => a.Status == AttendanceStatus.Leave);

            var totalMarked = totalPresent + totalAbsent + totalLate + totalLeave;

            var attendancePercentage = totalMarked == 0
                ? 0
                : Math.Round((decimal)(totalPresent + totalLate) / totalMarked * 100, 2);
            
            var totalExcusedAbsent = await attendance.CountAsync(
                    a => a.Status == AttendanceStatus.Absent_Excused);


            return new AttendanceStatisticsDto
            {
                TotalPresent = totalPresent,
                TotalAbsent = totalAbsent,
                TotalExcusedAbsent = totalExcusedAbsent,
                TotalLate = totalLate,
                TotalLeave = totalLeave,
                TotalStudentsMarked = totalMarked,
                AttendancePercentage = attendancePercentage
            };
        }

        public async Task<List<ClassWiseStudentDto>> GetClassWiseStudentStatisticsAsync()
        {
            var report = await appdb.student
                .GroupBy(s => s.Class)
                .Select(g => new ClassWiseStudentDto
                {
                    ClassName = g.Key,
                    TotalStudents = g.Count(),
                    ActiveStudents = g.Count(s => s.IsActive),
                    InactiveStudents = g.Count(s => !s.IsActive)
                })
                .OrderBy(r => r.ClassName)
                .ToListAsync();

            return report;
        }

        public async Task<List<DailyAttendanceTrendDto>> GetDailyAttendanceTrendAsync(DateOnly startDate, DateOnly endDate)
        {
            var attendance = await appdb.attendance
                .Where(a => a.Date >= startDate && a.Date <= endDate)
                .GroupBy(a => a.Date)
                .Select(g => new
                {
                    Date = g.Key,

                    TotalPresent = g.Count(a =>
                        a.Status == AttendanceStatus.Present),

                    TotalAbsent = g.Count(a =>
                        a.Status == AttendanceStatus.Absent),

                    TotalLate = g.Count(a =>
                        a.Status == AttendanceStatus.Late),

                    TotalLeave = g.Count(a =>
                        a.Status == AttendanceStatus.Leave)
                })
                .OrderBy(g => g.Date)
                .ToListAsync();

            var report = attendance.Select(a =>
            {
                var totalMarked = a.TotalPresent + a.TotalAbsent
                                + a.TotalLate + a.TotalLeave;

                var percentage = totalMarked == 0
                    ? 0
                    : Math.Round(
                        (decimal)(a.TotalPresent + a.TotalLate) / totalMarked * 100, 2);

                return new DailyAttendanceTrendDto
                {
                    Date = a.Date,
                    TotalPresent = a.TotalPresent,
                    TotalAbsent = a.TotalAbsent,
                    TotalLate = a.TotalLate,
                    TotalLeave = a.TotalLeave,
                    AttendancePercentage = percentage
                };
            }).ToList();

            return report;
        }

        public async Task<List<StudentAttendanceRankingDto>> GetStudentAttendanceRankingAsync()
        {
            var students = await appdb.student
                .Select(s => new
                {
                    s.Name,
                    s.StudentCode,

                    PresentDays = appdb.attendance.Count(a =>
                        a.StudentId == s.Id &&
                        a.Status == AttendanceStatus.Present),

                    AbsentDays = appdb.attendance.Count(a =>
                        a.StudentId == s.Id &&
                        a.Status == AttendanceStatus.Absent),

                    LateDays = appdb.attendance.Count(a =>
                        a.StudentId == s.Id &&
                        a.Status == AttendanceStatus.Late),

                    LeaveDays = appdb.attendance.Count(a =>
                        a.StudentId == s.Id &&
                        a.Status == AttendanceStatus.Leave)
                })
                .ToListAsync();

            var report = students
                .Select(s =>
                {
                    var totalDays = s.PresentDays + s.AbsentDays
                                  + s.LateDays + s.LeaveDays;

                    var percentage = totalDays == 0
                        ? 0
                        : Math.Round(
                            (decimal)(s.PresentDays + s.LateDays) /
                            totalDays * 100, 2);

                    return new StudentAttendanceRankingDto
                    {
                        StudentName = s.Name,
                        StudentCode = s.StudentCode,
                        TotalDaysMarked = totalDays,
                        PresentDays = s.PresentDays,
                        AbsentDays = s.AbsentDays,
                        LateDays = s.LateDays,
                        LeaveDays = s.LeaveDays,
                        AttendancePercentage = percentage
                    };
                })
                .Where(s => s.TotalDaysMarked > 0)
                .OrderByDescending(s => s.AttendancePercentage)
                .ThenByDescending(s => s.TotalDaysMarked)
                .Take(10)
                .ToList();

            return report;
        }

        public async Task<List<MonthlyFeeCollectionTrendDto>> GetMonthlyFeeCollectionTrendAsync(int year)
        {
            var monthlyData = await appdb.feepayment
                .Where(fp => !fp.IsCancelled && fp.PaymentDate.Year == year)
                .GroupBy(fp => fp.PaymentDate.Month)
                .Select(g => new
                {
                    Month = g.Key,
                    TotalCollected = g.Sum(fp => fp.PaidAmount),
                    TotalTransactions = g.Count()
                })
                .ToDictionaryAsync(x => x.Month);

            var report = Enumerable.Range(1, 12)
                .Select(month =>
                {
                    monthlyData.TryGetValue(month, out var data);

                    return new MonthlyFeeCollectionTrendDto
                    {
                        Month = System.Globalization.CultureInfo
                            .CurrentCulture.DateTimeFormat.GetMonthName(month),

                        TotalCollected = data?.TotalCollected ?? 0,
                        TotalTransactions = data?.TotalTransactions ?? 0
                    };
                })
                .ToList();

            return report;
        }

        public async Task<List<MonthlyExpenseTrendDto>> GetMonthlyExpenseTrendAsync(int year)
        {
            var monthlyData = await appdb.expense
                .Where(e => e.ExpenseDate.Year == year)
                .GroupBy(e => e.ExpenseDate.Month)
                .Select(g => new
                {
                    Month = g.Key,
                    TotalExpenses = g.Sum(e => e.Amount),
                    TotalTransactions = g.Count()
                })
                .ToDictionaryAsync(x => x.Month);

            var report = Enumerable.Range(1, 12)
                .Select(month =>
                {
                    monthlyData.TryGetValue(month, out var data);

                    return new MonthlyExpenseTrendDto
                    {
                        Month = System.Globalization.CultureInfo
                            .CurrentCulture.DateTimeFormat.GetMonthName(month),

                        TotalExpenses = data?.TotalExpenses ?? 0,
                        TotalTransactions = data?.TotalTransactions ?? 0
                    };
                })
                .ToList();

            return report;
        }


        public async Task<int> GetParentCountAsync()
        {
            return await appdb.parent.CountAsync();
        }

        public async Task<int> GetBatchCountAsync()
        {
            return await appdb.classbatch.CountAsync();
        }

        public async Task<int> GetTotalFeedbackCountAsync()
        {
            return await appdb.feedback.CountAsync();
        }

        public async Task<int> GetPendingFeedbackCountAsync()
        {
            return await appdb.feedback.CountAsync(
                f => f.Status == FeedbackStatus.Pending);
        }

        public async Task<int> GetRepliedFeedbackCountAsync()
        {
            return await appdb.feedback.CountAsync(f => f.Status == FeedbackStatus.Replied);
        }

        public async Task<int> GetTotalLeaveRequestCountAsync()
        {
            return await appdb.leaveRequests.CountAsync();
        }

        public async Task<int> GetPendingLeaveRequestCountAsync()
        {
            return await appdb.leaveRequests.CountAsync(l => l.Status == LeaveRequestStatus.Pending);
        }

        public async Task<int> GetApprovedLeaveRequestCountAsync()
        {
            return await appdb.leaveRequests.CountAsync(l => l.Status == LeaveRequestStatus.Approved);
        }

        public async Task<int> GetRejectedLeaveRequestCountAsync()
        {
            return await appdb.leaveRequests.CountAsync(l => l.Status == LeaveRequestStatus.Rejected);
        }


        public async Task<Staff?> GetStaffByUserIdAsync(int userId)
        {
            return await appdb.staff.FirstOrDefaultAsync(s => s.UserId == userId);
        }

        public async Task<int> GetStaffAssignedBatchCountAsync(int staffId)
        {
            return await appdb.classbatch.CountAsync(b => b.StaffId == staffId && b.IsActive);
        }

        public async Task<int> GetStaffAssignedStudentCountAsync(int staffId)
        {
            return await appdb.studentbatch
                .Where(sb =>
                    sb.IsActive &&
                    sb.ClassBatch.StaffId == staffId &&
                    sb.ClassBatch.IsActive).Select(sb => sb.StudentId).Distinct().CountAsync();
        }

        public async Task<int> GetStaffTodayAttendanceMarkedCountAsync(
            int staffId, DateOnly date)
        {
            var studentIds = appdb.studentbatch
                .Where(sb =>
                    sb.IsActive &&
                    sb.ClassBatch.StaffId == staffId &&
                    sb.ClassBatch.IsActive).Select(sb => sb.StudentId).Distinct();

            return await appdb.attendance.CountAsync(a => studentIds.Contains(a.StudentId) && a.Date == date);
        }

        public async Task<decimal> GetStaffTodayAttendancePercentageAsync(int staffId, DateOnly date)
        {
            var studentIds = appdb.studentbatch
                .Where(sb =>
                    sb.IsActive &&
                    sb.ClassBatch.StaffId == staffId &&
                    sb.ClassBatch.IsActive).Select(sb => sb.StudentId).Distinct();

            var records = await appdb.attendance.Where(a => studentIds.Contains(a.StudentId) && a.Date == date)
                                        .ToListAsync();

            if (records.Count == 0)
                return 0;

            int presentCount = records.Count(a => a.Status == AttendanceStatus.Present || a.Status == AttendanceStatus.Late);

            return Math.Round((decimal)presentCount / records.Count * 100, 2);
        }

        public async Task<int> GetStaffLeaveRequestCountAsync(int staffId)
        {
            var studentIds = appdb.studentbatch
                .Where(sb =>
                    sb.IsActive &&
                    sb.ClassBatch.StaffId == staffId &&
                    sb.ClassBatch.IsActive).Select(sb => sb.StudentId).Distinct();

            return await appdb.leaveRequests
                .CountAsync(l => studentIds.Contains(l.StudentId));
        }

        public async Task<int> GetStaffPendingLeaveRequestCountAsync(int staffId)
        {
            var studentIds = appdb.studentbatch
                .Where(sb =>
                    sb.IsActive &&
                    sb.ClassBatch.StaffId == staffId &&
                    sb.ClassBatch.IsActive).Select(sb => sb.StudentId).Distinct();

            return await appdb.leaveRequests.CountAsync(l => studentIds.Contains(l.StudentId) && l.Status == LeaveRequestStatus.Pending);
        }

        public async Task<int> GetStaffFeedbackCountAsync(int staffId)
        {
            var studentIds = appdb.studentbatch
                .Where(sb =>
                    sb.IsActive &&
                    sb.ClassBatch.StaffId == staffId &&
                    sb.ClassBatch.IsActive).Select(sb => sb.StudentId).Distinct();

            return await appdb.feedback.CountAsync(f => f.StudentId.HasValue && studentIds.Contains(f.StudentId.Value));
        }

        public async Task<int> GetStaffPendingFeedbackCountAsync(int staffId)
        {
            var studentIds = appdb.studentbatch
                .Where(sb =>
                    sb.IsActive &&
                    sb.ClassBatch.StaffId == staffId &&
                    sb.ClassBatch.IsActive).Select(sb => sb.StudentId).Distinct();

            return await appdb.feedback.CountAsync(f => f.StudentId.HasValue && studentIds.Contains(f.StudentId.Value) &&
                                                        f.Status == FeedbackStatus.Pending);
        }


        public async Task<AttendanceStatisticsDto> GetStudentAttendanceStatisticsAsync(
            int studentId)
        {
            var attendance = appdb.attendance.Where(a => a.StudentId == studentId);

            var totalPresent = await attendance.CountAsync(a => a.Status == AttendanceStatus.Present);

            var totalAbsent = await attendance.CountAsync(a => a.Status == AttendanceStatus.Absent);

            var totalLate = await attendance.CountAsync(a => a.Status == AttendanceStatus.Late);

            var totalLeave = await attendance.CountAsync(a => a.Status == AttendanceStatus.Leave);

            var totalExcusedAbsent = await attendance.CountAsync(a => a.Status == AttendanceStatus.Absent_Excused);

            var totalMarked = totalPresent + totalAbsent + totalLate + totalLeave;

            var attendancePercentage = totalMarked == 0? 0 : Math.Round(
                                    (decimal)(totalPresent + totalLate) / totalMarked * 100, 2);

            return new AttendanceStatisticsDto
            {
                TotalPresent = totalPresent,
                TotalAbsent = totalAbsent,
                TotalExcusedAbsent = totalExcusedAbsent,
                TotalLate = totalLate,
                TotalLeave = totalLeave,
                TotalStudentsMarked = totalMarked,
                AttendancePercentage = attendancePercentage
            };
        }


        public async Task<StudentFeeSummaryDto> GetStudentFeeSummaryAsync(int studentId)
        {
            var fees = await appdb.fee.Where(f => f.StudentId == studentId)
                .Select(f => new
                {
                    f.Id,
                    f.Amount,
                    f.DueDate
                }).ToListAsync();

            decimal totalFees = fees.Sum(f => f.Amount);

            decimal totalPaid = 0;
            decimal pendingFees = 0;
            decimal overdueFees = 0;

            foreach (var fee in fees)
            {
                var paidAmount = await appdb.feepayment.Where(p => p.FeeId == fee.Id && !p.IsCancelled).SumAsync(p => (decimal?)p.PaidAmount) ?? 0;

                totalPaid += paidAmount;

                var balance = Math.Max(0, fee.Amount - paidAmount);

                pendingFees += balance;

                if (fee.DueDate < DateOnly.FromDateTime(DateTime.Today))
                {
                    overdueFees += balance;
                }
            }

            return new StudentFeeSummaryDto
            {
                TotalFees = totalFees,
                TotalPaid = totalPaid,
                PendingFees = pendingFees,
                OverdueFees = overdueFees
            };
        }

        public async Task<List<TestResults>> GetStudentTestResultsAsync(int studentId)
        {
            return await appdb.testresults.Include(tr => tr.Test).Where(tr =>tr.StudentId == studentId &&
                                         tr.Test.IsActive).OrderByDescending(tr => tr.Test.TestDate).ToListAsync();
        }


        public async Task<List<LeaveRequest>> GetStudentLeaveRequestsAsync(int studentId)
        {
            return await appdb.leaveRequests.Include(l => l.Student).Where(l => l.StudentId == studentId)
                                            .OrderByDescending(l => l.RequestDate).ToListAsync();
        }

        public async Task<List<Feedback>> GetParentFeedbackAsync(int parentId)
        {
            return await appdb.feedback .Include(f => f.Parent)
                .Include(f => f.Student).Where(f => f.ParentId == parentId).OrderByDescending(f => f.CreatedAt)
                .ToListAsync();
        }

        public async Task<StudentStatisticsDto> GetStaffStudentStatisticsAsync(int staffId)
        {
            var studentIds = appdb.studentbatch
                .Where(sb =>
                    sb.IsActive &&
                    sb.ClassBatch.StaffId == staffId &&
                    sb.ClassBatch.IsActive)
                .Select(sb => sb.StudentId)
                .Distinct();

            var today = DateOnly.FromDateTime(DateTime.Today);
            var startDate = new DateOnly(today.Year, today.Month, 1);
            var endDate = startDate.AddMonths(1);

            return new StudentStatisticsDto
            {
                TotalStudents = await appdb.student
                    .CountAsync(s => studentIds.Contains(s.Id)),

                ActiveStudents = await appdb.student
                    .CountAsync(s => studentIds.Contains(s.Id) && s.IsActive),

                InactiveStudents = await appdb.student
                    .CountAsync(s => studentIds.Contains(s.Id) && !s.IsActive),

                NewAdmissionsThisMonth = await appdb.student
                    .CountAsync(s =>
                        studentIds.Contains(s.Id) &&
                        s.Admissiondate >= startDate &&
                        s.Admissiondate < endDate)
            };
        }

        public async Task<AttendanceStatisticsDto> GetStaffAttendanceStatisticsAsync(
    int staffId, DateOnly date)
        {
            var studentIds = appdb.studentbatch
                .Where(sb =>
                    sb.IsActive &&
                    sb.ClassBatch.StaffId == staffId &&
                    sb.ClassBatch.IsActive)
                .Select(sb => sb.StudentId)
                .Distinct();

            var attendance = appdb.attendance
                .Where(a =>
                    studentIds.Contains(a.StudentId) &&
                    a.Date == date);

            var totalPresent = await attendance.CountAsync(a => a.Status == AttendanceStatus.Present);

            var totalAbsent = await attendance.CountAsync(a => a.Status == AttendanceStatus.Absent);

            var totalLate = await attendance.CountAsync(a => a.Status == AttendanceStatus.Late);

            var totalLeave = await attendance.CountAsync(a => a.Status == AttendanceStatus.Leave);

            var totalExcusedAbsent = await attendance.CountAsync(a => a.Status == AttendanceStatus.Absent_Excused);

            var totalMarked = totalPresent + totalAbsent + totalLate + totalLeave;

            var percentage = totalMarked == 0
                ? 0
                : Math.Round(
                    (decimal)(totalPresent + totalLate) / totalMarked * 100, 2);

            return new AttendanceStatisticsDto
            {
                TotalPresent = totalPresent,
                TotalAbsent = totalAbsent,
                TotalLate = totalLate,
                TotalLeave = totalLeave,
                TotalExcusedAbsent = totalExcusedAbsent,
                TotalStudentsMarked = totalMarked,
                AttendancePercentage = percentage
            };
        }

        public async Task<List<ClassWiseStudentDto>> GetStaffClassWiseStudentStatisticsAsync(int staffId)
        {
            var studentIds = appdb.studentbatch
                .Where(sb =>
                    sb.IsActive &&
                    sb.ClassBatch.StaffId == staffId &&
                    sb.ClassBatch.IsActive)
                .Select(sb => sb.StudentId)
                .Distinct();

            var report = await appdb.student
                .Where(s => studentIds.Contains(s.Id))
                .GroupBy(s => s.Class)
                .Select(g => new ClassWiseStudentDto
                {
                    ClassName = g.Key,
                    TotalStudents = g.Count(),
                    ActiveStudents = g.Count(s => s.IsActive),
                    InactiveStudents = g.Count(s => !s.IsActive)
                })
                .OrderBy(r => r.ClassName)
                .ToListAsync();

            return report;
        }

        public async Task<List<DailyAttendanceTrendDto>> GetStaffDailyAttendanceTrendAsync(
    int staffId, DateOnly startDate, DateOnly endDate)
        {
            var studentIds = appdb.studentbatch
                .Where(sb =>
                    sb.IsActive &&
                    sb.ClassBatch.StaffId == staffId &&
                    sb.ClassBatch.IsActive)
                .Select(sb => sb.StudentId)
                .Distinct();

            var attendance = await appdb.attendance
                .Where(a =>
                    studentIds.Contains(a.StudentId) &&
                    a.Date >= startDate &&
                    a.Date <= endDate)
                .GroupBy(a => a.Date)
                .Select(g => new
                {
                    Date = g.Key,

                    TotalPresent = g.Count(a =>a.Status == AttendanceStatus.Present),

                    TotalAbsent = g.Count(a =>a.Status == AttendanceStatus.Absent),

                    TotalLate = g.Count(a =>a.Status == AttendanceStatus.Late),

                    TotalLeave = g.Count(a =>a.Status == AttendanceStatus.Leave)
                })
                .OrderBy(g => g.Date)
                .ToListAsync();

            return attendance.Select(a =>
            {
                var totalMarked = a.TotalPresent + a.TotalAbsent
                                + a.TotalLate + a.TotalLeave;

                var percentage = totalMarked == 0
                    ? 0
                    : Math.Round(
                        (decimal)(a.TotalPresent + a.TotalLate) /
                        totalMarked * 100, 2);

                return new DailyAttendanceTrendDto
                {
                    Date = a.Date,
                    TotalPresent = a.TotalPresent,
                    TotalAbsent = a.TotalAbsent,
                    TotalLate = a.TotalLate,
                    TotalLeave = a.TotalLeave,
                    AttendancePercentage = percentage
                };
            }).ToList();
        }

        public async Task<List<StudentAttendanceRankingDto>> GetStaffStudentAttendanceRankingAsync(
    int staffId)
        {
            var studentIds = appdb.studentbatch
                .Where(sb =>
                    sb.IsActive &&
                    sb.ClassBatch.StaffId == staffId &&
                    sb.ClassBatch.IsActive)
                .Select(sb => sb.StudentId)
                .Distinct();

            var students = await appdb.student
                .Where(s => studentIds.Contains(s.Id))
                .Select(s => new
                {
                    s.Name,
                    s.StudentCode,

                    PresentDays = appdb.attendance.Count(a =>a.StudentId == s.Id &&
                                                a.Status == AttendanceStatus.Present),

                    AbsentDays = appdb.attendance.Count(a => a.StudentId == s.Id &&
                                                    a.Status == AttendanceStatus.Absent),

                    LateDays = appdb.attendance.Count(a => a.StudentId == s.Id &&
                                                a.Status == AttendanceStatus.Late),

                    LeaveDays = appdb.attendance.Count(a => a.StudentId == s.Id &&
                                                 a.Status == AttendanceStatus.Leave)
                }).ToListAsync();

            return students
                .Select(s =>
                {
                    var totalDays = s.PresentDays + s.AbsentDays + s.LateDays + s.LeaveDays;

                    var percentage = totalDays == 0
                        ? 0
                        : Math.Round(
                            (decimal)(s.PresentDays + s.LateDays) /
                            totalDays * 100, 2);

                    return new StudentAttendanceRankingDto
                    {
                        StudentName = s.Name,
                        StudentCode = s.StudentCode,
                        TotalDaysMarked = totalDays,
                        PresentDays = s.PresentDays,
                        AbsentDays = s.AbsentDays,
                        LateDays = s.LateDays,
                        LeaveDays = s.LeaveDays,
                        AttendancePercentage = percentage
                    };
                })
                .Where(s => s.TotalDaysMarked > 0).OrderByDescending(s => s.AttendancePercentage)
                .ThenByDescending(s => s.TotalDaysMarked).Take(10).ToList();
        }
    }
}
