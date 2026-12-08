using Claritycodex.Data;
using Claritycodex.DTOs.OverdueFee;
using Claritycodex.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Claritycodex.Repositories
{
    public class OverdueFeeRepository : IOverdueFeeRepository
    {
        private readonly AppDbContext appdb;
        public OverdueFeeRepository(AppDbContext dbcontext)
        {
            appdb = dbcontext;
        }
        public async Task<List<OverdueFeeDto>> GetOverdueFeesAsync()
        {
            var today = DateOnly.FromDateTime(DateTime.Now);

            var fees = await appdb.fee.Include(f => f.Student).Where(f => f.DueDate < today).Select(f => new
            {
                f.Id,
                f.Student.StudentCode,
                f.Student.Name,
                f.FeeTitle,
                f.Amount,
                f.DueDate,
                TotalPaid = appdb.feepayment.Where(fp => fp.FeeId == f.Id && !fp.IsCancelled)
                        .Sum(fp => (decimal?)fp.PaidAmount) ?? 0
            }).ToListAsync();

            return fees
                .Where(f => f.Amount - f.TotalPaid > 0).Select(f => new OverdueFeeDto
                {
                    FeeId = f.Id,
                    StudentCode = f.StudentCode,
                    StudentName = f.Name,
                    FeeTitle = f.FeeTitle,
                    FeeAmount = f.Amount,
                    TotalPaid = f.TotalPaid,
                    BalanceAmount = f.Amount - f.TotalPaid,
                    DueDate = f.DueDate,
                    OverdueDays = today.DayNumber - f.DueDate.DayNumber


                }).ToList();

        }
    }
}
