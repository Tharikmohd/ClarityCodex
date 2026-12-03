using Claritycodex.DTOs.OverdueFee;

namespace Claritycodex.Interfaces.Repositories
{
    public interface IOverdueFeeRepository
    {
        Task<List<OverdueFeeDto>> GetOverdueFeesAsync();
    }
}