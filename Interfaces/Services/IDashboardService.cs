using Claritycodex.DTOs.Dashboard;
using Claritycodex.Models;

namespace Claritycodex.Interfaces.Services
{
    public interface IDashboardService
    {
        Task<DashboardDto> Summary();
        Task<ParentDashboardDto> ParentDashboardAsync(int userId);
        Task<FinancialDashboardDto> GetFinancialDashboardAsync();
        Task<List<MonthlyFinancialDto>> GetMonthlyFinancialReportAsync(int year);
        Task<List<RecentFeePaymentDto>> GetRecentFeePaymentsAsync();
        Task<List<StudentOutstandingFeeDto>> GetStudentOutstandingFeesAsync();
        Task<List<RecentExpenseDto>> GetRecentExpensesAsync();
        Task<StudentStatisticsDto> GetStudentStatisticsAsync();
        Task<AttendanceStatisticsDto> GetAttendanceStatisticsAsync(DateOnly date);
        Task<List<ClassWiseStudentDto>> GetClassWiseStudentStatisticsAsync();
        Task<List<DailyAttendanceTrendDto>> GetDailyAttendanceTrendAsync(DateOnly startDate, DateOnly endDate);
        Task<List<StudentAttendanceRankingDto>> GetStudentAttendanceRankingAsync();
        Task<List<MonthlyFeeCollectionTrendDto>> GetMonthlyFeeCollectionTrendAsync(int year);
        Task<List<MonthlyExpenseTrendDto>> GetMonthlyExpenseTrendAsync(int year);
        Task<DashboardOverviewDto> GetDashboardOverviewAsync();
        Task<AdminDashboardDto> GetAdminDashboardAsync();
        Task<StaffDashboardDto> GetStaffDashboardAsync(int userId);
        Task<StudentStatisticsDto> GetStaffStudentStatisticsAsync(int userId);

        Task<AttendanceStatisticsDto> GetStaffAttendanceStatisticsAsync(int userId, DateOnly date);

        Task<List<ClassWiseStudentDto>> GetStaffClassWiseStudentStatisticsAsync(int userId);

        Task<List<DailyAttendanceTrendDto>> GetStaffDailyAttendanceTrendAsync(int userId, DateOnly startDate, DateOnly endDate);

        Task<List<StudentAttendanceRankingDto>> GetStaffStudentAttendanceRankingAsync(int userId);
    }
}
