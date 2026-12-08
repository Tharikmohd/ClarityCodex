using Claritycodex.Data;
using Claritycodex.Interfaces.Repositories;
using Claritycodex.Models;
using Microsoft.EntityFrameworkCore;

namespace Claritycodex.Repositories
{
    public class FeePaymentRepository : IFeePaymentRepository
    {
        private readonly AppDbContext appdb;
        public FeePaymentRepository(AppDbContext dbContext)
        {
            appdb = dbContext;
        }
        public async Task AddAsync(FeePayment payment)
        {
            await appdb.feepayment.AddAsync(payment);
            await appdb.SaveChangesAsync();
        }

        public async Task<List<FeePayment>> GetAllAsync()
        {
            return await appdb.feepayment
                .AsNoTracking()
                .Include(f => f.Fee)
                .ThenInclude(f => f.Student)
                .OrderByDescending(a => a.PaymentDate)
                .ToListAsync();
        }

        public async Task<List<FeePayment>> GetByFeeIdAsync(int feeid)
        {
            return await appdb.feepayment
                .AsNoTracking()
                .Include(f => f.Fee)
                .ThenInclude(f => f.Student)
                .Where(fp => fp.FeeId == feeid)
                .OrderByDescending(fp => fp.PaymentDate)
                .ToListAsync();
        }

        public async Task<FeePayment?> GetByIdAsync(int id)
        {
            return await appdb.feepayment
                .Include(f => f.Fee)
                .ThenInclude(f => f.Student)
                .FirstOrDefaultAsync(fp => fp.Id == id);
        }

        public async Task<List<FeePayment>> GetByStudentCodeAsync(string studentcode)
        {
            return await appdb.feepayment
                .AsNoTracking()
                .Include(f => f.Fee)
                .ThenInclude(f => f.Student)
                .Where(fp => fp.Fee.Student.StudentCode == studentcode)
                .OrderByDescending(fp => fp.PaymentDate)
                .ToListAsync();
        }

        public async Task<Fee?> GetFeeByIdAsync(int feeid)
        {
            return await appdb.fee.AsNoTracking().Include(f => f.Student).ThenInclude(s => s.ParentStudents)
                                    .ThenInclude(ps => ps.Parent).FirstOrDefaultAsync(f => f.Id == feeid);
        }

        public async Task<decimal> GetTotalPaidByFeeIdAsync(int feeid)
        {
            return await appdb.feepayment
                .AsNoTracking()
                .Where(fp => fp.FeeId == feeid && !fp.IsCancelled)
                .SumAsync(fp => (decimal?)fp.PaidAmount) ?? 0;
        }

        public async Task<Dictionary<int, decimal>> GetTotalPaidPerFeeAsync()
        {
            return await appdb.feepayment
                .AsNoTracking()
                .Where(fp => !fp.IsCancelled)
                .GroupBy(fp => fp.FeeId)
                .Select(g => new { FeeId = g.Key, TotalPaid = g.Sum(fp => fp.PaidAmount) })
                .ToDictionaryAsync(x => x.FeeId, x => x.TotalPaid);
        }

        public async Task<List<Fee>> GetAllFeesAsync()
        {
            return await appdb.fee
                .AsNoTracking()
                .Include(f => f.Student)
                .ToListAsync();
        }

        public async Task<List<FeePayment>> GetPaymentsByParentIdAsync(int userid)
        {
            return await appdb.feepayment
                .AsNoTracking()
                .Include(fp => fp.Fee)
                .ThenInclude(f => f.Student)
                .Where(fp => fp.Fee.Student.ParentStudents.Any(ps => ps.Parent.UserId == userid))
                .OrderByDescending(fp => fp.PaymentDate)
                .ToListAsync();
        }

        public async Task UpdateAsync(FeePayment payment)
        {
            appdb.feepayment.Update(payment);
            await appdb.SaveChangesAsync();
        }

        public async Task<decimal> GetTotalDailyCollectionAsync(DateOnly date)
        {
            return await appdb.feepayment
                .Where(fp => !fp.IsCancelled &&
                             fp.PaymentDate.Date == date.ToDateTime(TimeOnly.MinValue))
                .SumAsync(fp => (decimal?)fp.PaidAmount) ?? 0;
        }

        public async Task<decimal> GetTotalMonthlyCollectionAsync(int year, int month)
        {
            return await appdb.feepayment
                .Where(fp => !fp.IsCancelled &&
                             fp.PaymentDate.Year == year &&
                             fp.PaymentDate.Month == month)
                .SumAsync(fp => (decimal?)fp.PaidAmount) ?? 0;
        }

        public async Task<decimal> GetTotalYearlyCollectionAsync(int year)
        {
            return await appdb.feepayment
                .Where(fp => !fp.IsCancelled &&
                             fp.PaymentDate.Year == year)
                .SumAsync(fp => (decimal?)fp.PaidAmount) ?? 0;
        }

        public async Task<List<FeePayment>> GetPaymentsByStudentAndMonthAsync(int studentId,int month,int year)
        {
            return await appdb.feepayment.AsNoTracking().Include(fp => fp.Fee)
                .ThenInclude(f => f.Student)
                .Where(fp =>
                    fp.Fee.StudentId == studentId &&
                    fp.PaymentDate.Month == month &&
                    fp.PaymentDate.Year == year &&
                    !fp.IsCancelled)
                .OrderBy(fp => fp.PaymentDate).ToListAsync();
        }
    }
}
