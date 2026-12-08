using Claritycodex.DTOs.Dashboard;
using Claritycodex.DTOs.Feedback;
using Claritycodex.DTOs.LeaveRequest;
using Claritycodex.Enums;
using Claritycodex.Interfaces.Repositories;
using Claritycodex.Interfaces.Services;

namespace Claritycodex.Services
{  
    public class DashboardService : IDashboardService
    {
        private readonly IDashboardRepository dashrepo;

        public DashboardService(IDashboardRepository repo)
        {
            dashrepo = repo;
        }


        public async Task<ParentDashboardDto> ParentDashboardAsync(int userId)
        {
            var parent = await dashrepo.GetParentByUserIdAsync(userId);

            if (parent == null)
            {
                throw new KeyNotFoundException("Parent details not found.");
            }

            var students = await dashrepo.GetStudentsByParentIdAsync(parent.Id);

            var studentDashboardList = new List<StudentDashboardDto>();

            foreach (var s in students)
            {
                // Attendance
                var attendance =await dashrepo.GetStudentAttendanceStatisticsAsync(s.Id);

                // Fees
                var feeSummary = await dashrepo.GetStudentFeeSummaryAsync(s.Id);

                // Test results
                var testResults = await dashrepo.GetStudentTestResultsAsync(s.Id);

                // Leave requests
                var leaveRequests = await dashrepo.GetStudentLeaveRequestsAsync(s.Id);

                var leaveSummary = new StudentLeaveSummaryDto
                {
                    TotalLeaveRequests = leaveRequests.Count,

                    PendingLeaveRequests = leaveRequests.Count(l => l.Status == LeaveRequestStatus.Pending),

                    ApprovedLeaveRequests = leaveRequests.Count(l => l.Status == LeaveRequestStatus.Approved),
                    CancelledLeaveRequests = leaveRequests.Count(l => l.Status == LeaveRequestStatus.Cancelled),
                    RejectedLeaveRequests = leaveRequests.Count(l => l.Status == LeaveRequestStatus.Rejected),
                        

                    RecentLeaveRequests = leaveRequests.Take(5)
                        .Select(l => new LeaveRequestDto
                        {
                            Id = l.Id,
                            StudentCode = s.StudentCode,
                            StudentName = s.Name,
                            FromDate = l.FromDate,
                            ToDate = l.ToDate,
                            Reason = l.Reason,
                            RequestDate = l.RequestDate,
                            Status = l.Status,
                            ReviewRemarks = l.ReviewRemarks
                        }).ToList()
                };

                var studentDashboard = new StudentDashboardDto
                {
                    StudentCode = s.StudentCode,
                    Name = s.Name,
                    Class = s.Class,
                    Board = s.Board,
                    SchoolName = s.SchoolName,
                    IsActive = s.IsActive,

                    Attendance = attendance,

                    FeeSummary = feeSummary,

                    TestResults = testResults.Select(tr =>
                        new StudentTestResultDto
                        {
                            TestCode = tr.Test.TestCode,
                            TestName = tr.Test.TestName,
                            Subject = tr.Test.Subject,
                            TestDate = tr.Test.TestDate,
                            Marks = tr.Marks,
                            MaxMarks = tr.Test.MaxMarks,

                            Percentage = tr.Test.MaxMarks > 0 ? Math.Round(
                                    (decimal)(tr.Marks / tr.Test.MaxMarks * 100), 2): 0,

                            Grade = tr.Grade.ToString()
                        }).ToList(),

                    LeaveSummary = leaveSummary
                };

                studentDashboardList.Add(studentDashboard);
            }
            var parentFeedback = await dashrepo.GetParentFeedbackAsync(parent.Id);

            var feedbackSummary = new ParentFeedbackSummaryDto
            {
                TotalFeedback = parentFeedback.Count,

                PendingFeedback = parentFeedback.Count(f => f.Status == FeedbackStatus.Pending),

                RepliedFeedback = parentFeedback.Count(f => f.Status == FeedbackStatus.Replied),

                RecentFeedback = parentFeedback.Take(5)
                    .Select(f => new FeedbackDto
                    {
                        Id = f.Id,
                        ParentName = parent.FullName,
                        StudentCode = f.Student?.StudentCode,
                        StudentName = f.Student?.Name,
                        Message = f.Message,
                        Status = f.Status,
                        AdminReply = f.AdminReply,
                        CreatedAt = f.CreatedAt,
                        RepliedAt = f.RepliedAt
                    }).ToList()
            };

            return new ParentDashboardDto
            {
                ParentCode = parent.ParentCode,
                ParentName = parent.FullName,
                MobileNo = parent.Mobileno,
                Address = parent.Address,

                TotalStudents = students.Count,

                Students = studentDashboardList,
                FeedbackSummary = feedbackSummary

            };
        }


        public async Task<DashboardDto> Summary()
        {
            var sum = new DashboardDto
            {
                UsersCount = await dashrepo.GetAllUsercountAsync(),

                studentcount = await dashrepo.GetStudentcountAsync(),
                staffcount = await dashrepo.GetStaffcountAsync(),
                admincount = await dashrepo.GetAdmincountAsync()
            };

            return sum;

        }

        public async Task<FinancialDashboardDto> GetFinancialDashboardAsync()
        {
            var totalStudents = await dashrepo.GetStudentcountAsync();

            var activeStudents = await dashrepo.GetActiveStudentCountAsync();

            var totalCollection = await dashrepo.GetTotalCollectionAsync();

            var pendingFees = await dashrepo.GetPendingFeesAsync();

            var overdueFees = await dashrepo.GetOverdueFeesAsync();

            var totalExpenses = await dashrepo.GetTotalExpensesAsync();

            return new FinancialDashboardDto
            {
                TotalStudents = totalStudents,
                ActiveStudents = activeStudents,
                TotalCollection = totalCollection,
                PendingFees = pendingFees,
                OverdueFees = overdueFees,
                TotalExpenses = totalExpenses,
                NetIncome = totalCollection - totalExpenses
            };
        }

        public async Task<List<MonthlyFinancialDto>> GetMonthlyFinancialReportAsync(int year)
        {
            if (year < 2000)
                throw new ArgumentException("Invalid year.");

            var report = await dashrepo.GetMonthlyFinancialReportAsync(year);

            return report;
        }

        public async Task<List<RecentFeePaymentDto>> GetRecentFeePaymentsAsync()
        {
            var payments = await dashrepo.GetRecentFeePaymentsAsync();

            return payments;
        }
        public async Task<List<StudentOutstandingFeeDto>> GetStudentOutstandingFeesAsync()
        {
            var report = await dashrepo.GetStudentOutstandingFeesAsync();

            return report;
        }

        public async Task<List<RecentExpenseDto>> GetRecentExpensesAsync()
        {
            var expenses = await dashrepo.GetRecentExpensesAsync();
            return expenses;
        }

        public async Task<StudentStatisticsDto> GetStudentStatisticsAsync()
        {
            var totalStudents = await dashrepo.GetStudentcountAsync();
            var activeStudents = await dashrepo.GetActiveStudentCountAsync();
            var inactiveStudents = await dashrepo.GetInactiveStudentCountAsync();
            var newAdmissions = await dashrepo.GetNewAdmissionsThisMonthAsync();

            return new StudentStatisticsDto
            {
                TotalStudents = totalStudents,
                ActiveStudents = activeStudents,
                InactiveStudents = inactiveStudents,
                NewAdmissionsThisMonth = newAdmissions
            };
        }

        public async Task<AttendanceStatisticsDto> GetAttendanceStatisticsAsync(DateOnly date)
        {
            var result = await dashrepo.GetAttendanceStatisticsAsync(date);
            return result;
        }

        public async Task<List<ClassWiseStudentDto>> GetClassWiseStudentStatisticsAsync()
        {
            var result = await dashrepo.GetClassWiseStudentStatisticsAsync();
            return result;
        }

        public async Task<List<DailyAttendanceTrendDto>> GetDailyAttendanceTrendAsync(DateOnly startDate, DateOnly endDate)
        {
            if (startDate > endDate)
                throw new ArgumentException("Start date cannot be greater than end date.");

            var result = await dashrepo.GetDailyAttendanceTrendAsync(
                startDate, endDate);

            return result;
        }

        public async Task<List<StudentAttendanceRankingDto>> GetStudentAttendanceRankingAsync()
        {
            var result = await dashrepo.GetStudentAttendanceRankingAsync();
            return result;
        }

        public async Task<List<MonthlyFeeCollectionTrendDto>> GetMonthlyFeeCollectionTrendAsync(int year)
        {
            if (year < 2000)
                throw new ArgumentException("Invalid year.");

            var report = await dashrepo.GetMonthlyFeeCollectionTrendAsync(year);

            for (int i = 0; i < report.Count; i++)
            {
                if (i == 0 || report[i - 1].TotalCollected == 0)
                {
                    report[i].GrowthPercentage = 0;
                    continue;
                }

                var previousMonth = report[i - 1].TotalCollected;
                var currentMonth = report[i].TotalCollected;

                report[i].GrowthPercentage = Math.Round(
                    (currentMonth - previousMonth) / previousMonth * 100, 2);
            }

            return report;
        }

        public async Task<List<MonthlyExpenseTrendDto>> GetMonthlyExpenseTrendAsync(int year)
        {
            if (year < 2000)
                throw new ArgumentException("Invalid year.");

            var report = await dashrepo.GetMonthlyExpenseTrendAsync(year);

            for (int i = 0; i < report.Count; i++)
            {
                if (i == 0 || report[i - 1].TotalExpenses == 0)
                {
                    report[i].GrowthPercentage = 0;
                    continue;
                }

                var previousMonth = report[i - 1].TotalExpenses;
                var currentMonth = report[i].TotalExpenses;

                report[i].GrowthPercentage = Math.Round(
                    (currentMonth - previousMonth) / previousMonth * 100, 2);
            }

            return report;
        }

        public async Task<DashboardOverviewDto> GetDashboardOverviewAsync()
        {
            var today = DateOnly.FromDateTime(DateTime.Today);

            var totalUsers = await  dashrepo.GetAllUsercountAsync();
            var totalStudents = await dashrepo.GetStudentcountAsync();
            var activeStudents = await dashrepo.GetActiveStudentCountAsync();

            var totalCollection = await dashrepo.GetTotalCollectionAsync();
            var pendingFees = await dashrepo.GetPendingFeesAsync();
            var overdueFees = await dashrepo.GetOverdueFeesAsync();

            var totalExpenses = await dashrepo.GetTotalExpensesAsync();

            var attendance = await dashrepo.GetAttendanceStatisticsAsync(today);

            return new DashboardOverviewDto
            {
                TotalUsers = totalUsers,
                TotalStudents = totalStudents,
                ActiveStudents = activeStudents,
                TotalCollection = totalCollection,
                PendingFees = pendingFees,
                OverdueFees = overdueFees,
                TotalExpenses = totalExpenses,
                NetIncome = totalCollection - totalExpenses,
                TodayAttendancePercentage = attendance.AttendancePercentage
            };
        }


        public async Task<AdminDashboardDto> GetAdminDashboardAsync()
        {
            var today = DateOnly.FromDateTime(DateTime.Today);

            // User statistics
            var totalUsers = await dashrepo.GetAllUsercountAsync();
            var totalStudents = await dashrepo.GetStudentcountAsync();
            var activeStudents = await dashrepo.GetActiveStudentCountAsync();
            var totalStaff = await dashrepo.GetStaffcountAsync();
            var totalAdmins = await dashrepo.GetAdmincountAsync();
            var totalParents = await dashrepo.GetParentCountAsync();
            var totalBatches = await dashrepo.GetBatchCountAsync();

            // Financial statistics
            var totalCollection = await dashrepo.GetTotalCollectionAsync();
            var pendingFees = await dashrepo.GetPendingFeesAsync();
            var overdueFees = await dashrepo.GetOverdueFeesAsync();
            var totalExpenses = await dashrepo.GetTotalExpensesAsync();

            // Attendance
            var attendance = await dashrepo.GetAttendanceStatisticsAsync(today);

            // Feedback
            var totalFeedback = await dashrepo.GetTotalFeedbackCountAsync();
            var pendingFeedback = await dashrepo.GetPendingFeedbackCountAsync();
            var repliedFeedback = await dashrepo.GetRepliedFeedbackCountAsync();

            // Leave requests
            var totalLeaveRequests = await dashrepo.GetTotalLeaveRequestCountAsync();
            var pendingLeaveRequests = await dashrepo.GetPendingLeaveRequestCountAsync();
            var approvedLeaveRequests = await dashrepo.GetApprovedLeaveRequestCountAsync();
            var rejectedLeaveRequests = await dashrepo.GetRejectedLeaveRequestCountAsync();

            return new AdminDashboardDto
            {
                TotalUsers = totalUsers,
                TotalStudents = totalStudents,
                ActiveStudents = activeStudents,
                TotalStaff = totalStaff,
                TotalAdmins = totalAdmins,
                TotalParents = totalParents,
                TotalBatches = totalBatches,

                TotalCollection = totalCollection,
                PendingFees = pendingFees,
                OverdueFees = overdueFees,
                TotalExpenses = totalExpenses,
                NetIncome = totalCollection - totalExpenses,

                TodayAttendancePercentage = attendance.AttendancePercentage,

                TotalFeedback = totalFeedback,
                PendingFeedback = pendingFeedback,
                RepliedFeedback = repliedFeedback,

                TotalLeaveRequests = totalLeaveRequests,
                PendingLeaveRequests = pendingLeaveRequests,
                ApprovedLeaveRequests = approvedLeaveRequests,
                RejectedLeaveRequests = rejectedLeaveRequests
            };
        }


        public async Task<StaffDashboardDto> GetStaffDashboardAsync(int userId)
        {
            var staff = await dashrepo.GetStaffByUserIdAsync(userId);

            if (staff == null)
            {
                throw new KeyNotFoundException("Staff details not found.");
            }

            var today = DateOnly.FromDateTime(DateTime.Today);

            var totalBatches = await dashrepo.GetStaffAssignedBatchCountAsync(staff.Id);

            var totalStudents = await dashrepo.GetStaffAssignedStudentCountAsync(staff.Id);

            var attendanceMarked = await dashrepo.GetStaffTodayAttendanceMarkedCountAsync(staff.Id, today);

            var attendancePercentage = await dashrepo.GetStaffTodayAttendancePercentageAsync(staff.Id, today);

            var totalLeaveRequests = await dashrepo.GetStaffLeaveRequestCountAsync(staff.Id);

            var pendingLeaveRequests = await dashrepo.GetStaffPendingLeaveRequestCountAsync(staff.Id);

            var totalFeedback = await dashrepo.GetStaffFeedbackCountAsync(staff.Id);

            var pendingFeedback = await dashrepo.GetStaffPendingFeedbackCountAsync(staff.Id);

            return new StaffDashboardDto
            {
                TotalAssignedBatches = totalBatches,
                TotalAssignedStudents = totalStudents,

                TodayAttendanceMarked = attendanceMarked,
                TodayAttendancePercentage = attendancePercentage,

                TotalLeaveRequests = totalLeaveRequests,
                PendingLeaveRequests = pendingLeaveRequests,

                TotalFeedback = totalFeedback,
                PendingFeedback = pendingFeedback
            };
        }

        public async Task<StudentStatisticsDto> GetStaffStudentStatisticsAsync(int userId)
        {
            var staff = await dashrepo.GetStaffByUserIdAsync(userId);

            if (staff == null)
            {
                throw new KeyNotFoundException("Staff details not found.");
            }

            return await dashrepo.GetStaffStudentStatisticsAsync(staff.Id);
        }

        public async Task<AttendanceStatisticsDto> GetStaffAttendanceStatisticsAsync(int userId, DateOnly date)
        {
            var staff = await dashrepo.GetStaffByUserIdAsync(userId);

            if (staff == null)
            {
                throw new KeyNotFoundException("Staff details not found.");
            }

            return await dashrepo.GetStaffAttendanceStatisticsAsync(staff.Id, date);
        }

        public async Task<List<ClassWiseStudentDto>> GetStaffClassWiseStudentStatisticsAsync(int userId)
        {
            var staff = await dashrepo.GetStaffByUserIdAsync(userId);

            if (staff == null)
            {
                throw new KeyNotFoundException("Staff details not found.");
            }

            return await dashrepo.GetStaffClassWiseStudentStatisticsAsync(staff.Id);
        }

        public async Task<List<DailyAttendanceTrendDto>> GetStaffDailyAttendanceTrendAsync(int userId, DateOnly startDate, DateOnly endDate)
        {
            var staff = await dashrepo.GetStaffByUserIdAsync(userId);

            if (staff == null)
            {
                throw new KeyNotFoundException("Staff details not found.");
            }

            return await dashrepo.GetStaffDailyAttendanceTrendAsync(staff.Id, startDate, endDate);
        }

        public async Task<List<StudentAttendanceRankingDto>> GetStaffStudentAttendanceRankingAsync(int userId)
        {
            var staff = await dashrepo.GetStaffByUserIdAsync(userId);

            if (staff == null)
            {
                throw new KeyNotFoundException("Staff details not found.");
            }

            return await dashrepo.GetStaffStudentAttendanceRankingAsync(staff.Id);
        }
    }
}
