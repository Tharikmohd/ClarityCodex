using Claritycodex.DTOs.FeeDashboard;

namespace Claritycodex.Interfaces.Repositories
{
    public interface IFeeDashboardRepository
    {
        Task<FeeDashboardSummaryDto> GetDashboardSummaryAsync();
    }
}