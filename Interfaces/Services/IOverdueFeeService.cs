using Claritycodex.DTOs.OverdueFee;

namespace Claritycodex.Interfaces.Services
{
    public interface IOverdueFeeService
    {
        Task <List<OverdueFeeDto>> GetOverdueFeesAsync();
    }
}
