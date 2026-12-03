using Claritycodex.DTOs.FeeDashboard;
using Claritycodex.Interfaces.Repositories;
using Claritycodex.Interfaces.Services;

namespace Claritycodex.Services
{
    public class FeeDashboardService : IFeeDashboardService
    {
        private readonly IFeeDashboardRepository feedashrepo;
        public FeeDashboardService(IFeeDashboardRepository dashrepo)
        {
            feedashrepo = dashrepo;
        }
        public async Task<FeeDashboardSummaryDto> GetDashboardSummaryAsync()
        {
            var summary = await feedashrepo.GetDashboardSummaryAsync();

            return summary;

        }
    }
}
