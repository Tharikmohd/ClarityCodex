using Claritycodex.Models;

namespace Claritycodex.Interfaces.Repositories
{
    public interface IFeePaymentRepository
    {
        Task AddAsync(FeePayment payment);
        Task<List<FeePayment>> GetAllAsync();
        Task<FeePayment?> GetByIdAsync(int id);
        Task<List<FeePayment>> GetByFeeIdAsync(int feeid);
        Task<List<FeePayment>> GetByStudentCodeAsync(string studentcode);
        Task<Fee?> GetFeeByIdAsync(int feeid);
        Task<decimal> GetTotalPaidByFeeIdAsync(int feeid);
        Task<Dictionary<int, decimal>> GetTotalPaidPerFeeAsync();
        Task<List<Fee>> GetAllFeesAsync();
        Task<List<FeePayment>> GetPaymentsByParentIdAsync(int userid);
        Task UpdateAsync(FeePayment payment);
        Task<decimal> GetTotalDailyCollectionAsync(DateOnly date);
        Task<decimal> GetTotalMonthlyCollectionAsync(int year, int month);
        Task<decimal> GetTotalYearlyCollectionAsync(int year);

        Task<List<FeePayment>> GetPaymentsByStudentAndMonthAsync(int studentId,int month,int year);

    }
}