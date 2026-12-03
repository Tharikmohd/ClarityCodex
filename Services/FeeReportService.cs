using Claritycodex.DTOs.FeeReports;
using Claritycodex.Interfaces.Repositories;
using Claritycodex.Interfaces.Services;

namespace Claritycodex.Services
{
    public class FeeReportService : IFeeReportService
    {
        private readonly IFeeReportRepository feereportrepo;

        public FeeReportService(IFeeReportRepository feerepo)
        {
            feereportrepo = feerepo;
        }

        public async Task<FeeCollectionReportDto> GetDailyCollectionAsync(DateOnly date)
        {
            var report = await feereportrepo.GetDailyCollectionAsync(date);

            return CheckReport(report, $"No payment transactions found for {date}.");
        }

        public async Task<FeeCollectionReportDto> GetMonthlyCollectionAsync(int year, int month)
        {
            if (month < 1 || month > 12)
                throw new ArgumentException("Month must be between 1 and 12.");

            if (year < 2000)
                throw new ArgumentException("Invalid year.");

            var report = await feereportrepo.GetMonthlyCollectionAsync(year, month);

            return CheckReport(report, $"No payment transactions found for {month}/{year}.");
        }

        public async Task<FeeCollectionReportDto> GetYearlyCollectionAsync(int year)
        {
            if (year < 2000)
                throw new ArgumentException("Invalid year.");

            var report = await feereportrepo.GetYearlyCollectionAsync(year);

            return CheckReport(report, $"No payment transactions found for {year}.");
        }

        private FeeCollectionReportDto CheckReport(
            FeeCollectionReportDto report, string message)
        {
            if (report.TotalTransactions == 0)
            {
                report.Success = false;
                report.Message = message;
                return report;
            }

            report.Success = true;
            report.Message = "Collection report retrieved successfully.";

            return report;
        }

        public async Task<List<PaymentMethodReportDto>> GetPaymentMethodReportAsync()
        {
            var report = await feereportrepo.GetPaymentMethodReportAsync();

            return report;
        }

        public async Task<List<MonthlyCollectionReportDto>> GetMonthlyCollectionComparisonAsync(int year)
        {
            if (year < 2000)
            {
                throw new ArgumentException("Invalid year.");
            }

            var report = await feereportrepo.GetMonthlyCollectionComparisonAsync(year);

            return report;
        }
    }
}