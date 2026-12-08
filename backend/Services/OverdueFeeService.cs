using Claritycodex.DTOs.OverdueFee;
using Claritycodex.Interfaces.Repositories;
using Claritycodex.Interfaces.Services;

namespace Claritycodex.Services
{
    public class OverdueFeeService : IOverdueFeeService
    {
        private readonly IOverdueFeeRepository overduerepo;
        public OverdueFeeService(IOverdueFeeRepository overdue)
        {
            overduerepo = overdue;
        }
        public async Task<List<OverdueFeeDto>> GetOverdueFeesAsync()
        {
            var due = await overduerepo.GetOverdueFeesAsync();
            return due;
        }
    }
}
