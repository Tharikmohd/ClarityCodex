using Claritycodex.DTOs.Auth;
using Claritycodex.DTOs.MonthlyReport;

namespace Claritycodex.Interfaces.Services
{
    public interface IMonthlyReportService
    {
        Task<AuthResponseDto> PublishMonthlyReportAsync(int userId,MonthlyReportPublishDto dto);

        Task<MonthlyReportDto?> GetMonthlyReportAsync(int userId,string role,int studentId,int month,int year);

        Task<List<MonthlyReportDto>> GetMonthlyReportsAsync(int userId,string role,string? className,int month,int year);
    }
}