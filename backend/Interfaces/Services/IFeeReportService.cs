using Claritycodex.DTOs.FeeReports;

namespace Claritycodex.Interfaces.Services
{
    public interface IFeeReportService
    {
        Task<FeeCollectionReportDto> GetDailyCollectionAsync(DateOnly date);
        Task<FeeCollectionReportDto> GetMonthlyCollectionAsync(int year, int month);
        Task<FeeCollectionReportDto> GetYearlyCollectionAsync(int year);
        Task<List<PaymentMethodReportDto>> GetPaymentMethodReportAsync();
        Task<List<MonthlyCollectionReportDto>> GetMonthlyCollectionComparisonAsync(int year);
    }
}