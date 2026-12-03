using Claritycodex.DTOs.Dashboard;
using Claritycodex.Models;

namespace Claritycodex.Interfaces.Repositories
{
    public interface IDashboardRepository
    {
        Task<int> GetAllUsercountAsync();
        Task<int> GetStudentcountAsync();
        Task<int> GetStaffcountAsync();
        Task<int> GetAdmincountAsync();
        Task<Parent?> GetParentByUserIdAsync(int userId);
        Task<List<Student>> GetStudentsByParentIdAsync(int parentId);
        Task<int> GetActiveStudentCountAsync();
        Task<decimal> GetTotalCollectionAsync();
        Task<decimal> GetPendingFeesAsync();
        Task<decimal> GetOverdueFeesAsync();
        Task<decimal> GetTotalExpensesAsync();
        Task<List<MonthlyFinancialDto>> GetMonthlyFinancialReportAsync(int year);
        Task<List<RecentFeePaymentDto>> GetRecentFeePaymentsAsync();
        Task<List<StudentOutstandingFeeDto>> GetStudentOutstandingFeesAsync();
        Task<List<RecentExpenseDto>> GetRecentExpensesAsync();
        Task<int> GetInactiveStudentCountAsync();
        Task<int> GetNewAdmissionsThisMonthAsync();
        Task<AttendanceStatisticsDto> GetAttendanceStatisticsAsync(DateOnly date);
        Task<List<ClassWiseStudentDto>> GetClassWiseStudentStatisticsAsync();
        Task<List<DailyAttendanceTrendDto>> GetDailyAttendanceTrendAsync(DateOnly startDate, DateOnly endDate);
        Task<List<StudentAttendanceRankingDto>> GetStudentAttendanceRankingAsync();
        Task<List<MonthlyFeeCollectionTrendDto>> GetMonthlyFeeCollectionTrendAsync(int year);
        Task<List<MonthlyExpenseTrendDto>> GetMonthlyExpenseTrendAsync(int year);
        Task<int> GetParentCountAsync();
        Task<int> GetBatchCountAsync();
        Task<int> GetTotalFeedbackCountAsync();
        Task<int> GetPendingFeedbackCountAsync();
        Task<int> GetRepliedFeedbackCountAsync();
        Task<int> GetTotalLeaveRequestCountAsync();
        Task<int> GetPendingLeaveRequestCountAsync();
        Task<int> GetApprovedLeaveRequestCountAsync();
        Task<int> GetRejectedLeaveRequestCountAsync();
        Task<Staff?> GetStaffByUserIdAsync(int userId);
        Task<int> GetStaffAssignedBatchCountAsync(int staffId);
        Task<int> GetStaffAssignedStudentCountAsync(int staffId);
        Task<int> GetStaffTodayAttendanceMarkedCountAsync(int staffId, DateOnly date);
        Task<decimal> GetStaffTodayAttendancePercentageAsync(int staffId, DateOnly date);
        Task<int> GetStaffLeaveRequestCountAsync(int staffId);
        Task<int> GetStaffPendingLeaveRequestCountAsync(int staffId);
        Task<int> GetStaffFeedbackCountAsync(int staffId);
        Task<int> GetStaffPendingFeedbackCountAsync(int staffId);
        Task<AttendanceStatisticsDto> GetStudentAttendanceStatisticsAsync(int studentId);
        Task<StudentFeeSummaryDto> GetStudentFeeSummaryAsync(int studentId);
        Task<List<TestResults>> GetStudentTestResultsAsync(int studentId);
        Task<List<LeaveRequest>> GetStudentLeaveRequestsAsync(int studentId);
        Task<List<Feedback>> GetParentFeedbackAsync(int parentId);
        Task<StudentStatisticsDto> GetStaffStudentStatisticsAsync(int staffId);

        Task<AttendanceStatisticsDto> GetStaffAttendanceStatisticsAsync( int staffId, DateOnly date);

        Task<List<ClassWiseStudentDto>> GetStaffClassWiseStudentStatisticsAsync(int staffId);

        Task<List<DailyAttendanceTrendDto>> GetStaffDailyAttendanceTrendAsync(int staffId, DateOnly startDate, DateOnly endDate);

        Task<List<StudentAttendanceRankingDto>> GetStaffStudentAttendanceRankingAsync(int staffId);


    }
}
