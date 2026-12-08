using Claritycodex.DTOs.FeeDashboard;
using Claritycodex.Interfaces.Repositories;
using Claritycodex.Data;
using Microsoft.EntityFrameworkCore;

namespace Claritycodex.Repositories
{
    public class FeeDashboardRepository : IFeeDashboardRepository
    {
        private readonly AppDbContext appdb;

        public FeeDashboardRepository(AppDbContext dbcontext)
        {
            appdb = dbcontext;
        }

        public async Task<FeeDashboardSummaryDto> GetDashboardSummaryAsync()
        {
            var totalFees = await appdb.fee.SumAsync(f => (decimal?)f.Amount) ?? 0;

            var totalCollected = await appdb.feepayment.Where(fp => !fp.IsCancelled)
                            .SumAsync(fp => (decimal?)fp.PaidAmount) ?? 0;

            var totalCancelled = await appdb.feepayment.Where(fp => fp.IsCancelled)
                              .SumAsync(fp => (decimal?)fp.PaidAmount) ?? 0;

            var totalStudents = await appdb.fee.Select(f => f.StudentId).Distinct()
                                          .CountAsync();

            var totalFeeRecords = await appdb.fee.CountAsync();

            return new FeeDashboardSummaryDto
            {
                TotalFeesAssigned = totalFees,
                TotalCollected = totalCollected,
                TotalPending = totalFees - totalCollected,
                TotalCancelledPayments = totalCancelled,
                TotalStudents = totalStudents,
                TotalFeeRecords = totalFeeRecords
            };
        }
    }
}