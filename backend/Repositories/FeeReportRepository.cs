using Claritycodex.Data;
using Claritycodex.DTOs.FeeReports;
using Claritycodex.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Claritycodex.Repositories
{
    public class FeeReportRepository : IFeeReportRepository
    {
        private readonly AppDbContext appdb;
        public FeeReportRepository(AppDbContext dbContext)
        {
            appdb = dbContext;
        }
        public async Task<FeeCollectionReportDto> GetDailyCollectionAsync(DateOnly date)
        {
            var payment = appdb.feepayment.Where(fp => !fp.IsCancelled 
                                && fp.PaymentDate.Date == date.ToDateTime(TimeOnly.MinValue).Date);
            
            var totalCollected = await payment.SumAsync(fp => (decimal?)fp.PaidAmount) ?? 0;

            var totalTransaction = await payment.CountAsync();

            return new FeeCollectionReportDto
            {
                TotalCollected = totalCollected,
                TotalTransactions = totalTransaction
            };
        }

        public async Task<FeeCollectionReportDto> GetMonthlyCollectionAsync(int year, int month)
        {
            var payments = appdb.feepayment.Where(fp =>!fp.IsCancelled &&fp.PaymentDate.Year == year && fp.PaymentDate.Month == month);

            var totalCollected = await payments.SumAsync(fp => (decimal?)fp.PaidAmount) ?? 0;

            var totalTransactions = await payments.CountAsync();

            return new FeeCollectionReportDto
            {
                TotalCollected = totalCollected,
                TotalTransactions = totalTransactions
            };
        }

        public async Task<FeeCollectionReportDto> GetYearlyCollectionAsync(int year)
        {
            var payments = appdb.feepayment.Where(fp =>
                    !fp.IsCancelled &&
                    fp.PaymentDate.Year == year);

            var totalCollected = await payments
                .SumAsync(fp => (decimal?)fp.PaidAmount) ?? 0;

            var totalTransactions = await payments.CountAsync();

            return new FeeCollectionReportDto
            {
                TotalCollected = totalCollected,
                TotalTransactions = totalTransactions
            };
        }

        public async Task<List<PaymentMethodReportDto>> GetPaymentMethodReportAsync()
        {
            var report = await appdb.feepayment.Where(fp => !fp.IsCancelled).GroupBy(fp => fp.PaymentMethod)
                .Select(g => new PaymentMethodReportDto
                {
                    PaymentMethod = g.Key,
                    TotalCollected = g.Sum(fp => fp.PaidAmount),
                    TotalTransactions = g.Count()
                })
                .ToListAsync();

            return report;
        }

        public async Task<List<MonthlyCollectionReportDto>> GetMonthlyCollectionComparisonAsync(int year)
        {
            var report = await appdb.feepayment.Where(fp => !fp.IsCancelled && fp.PaymentDate.Year == year).GroupBy(fp => fp.PaymentDate.Month)
                .Select(g => new MonthlyCollectionReportDto
                {
                    Month = g.Key,
                    MonthName = System.Globalization.CultureInfo
                        .CurrentCulture.DateTimeFormat.GetMonthName(g.Key),
                    TotalCollected = g.Sum(fp => fp.PaidAmount),
                    TotalTransactions = g.Count()
                })
                .OrderBy(r => r.Month)
                .ToListAsync();

            return report;
        }
    }
}
