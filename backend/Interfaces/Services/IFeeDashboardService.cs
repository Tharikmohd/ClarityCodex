using Claritycodex.DTOs.FeeDashboard;

namespace Claritycodex.Interfaces.Services
{
    public interface IFeeDashboardService
    {
        Task<FeeDashboardSummaryDto> GetDashboardSummaryAsync();
    }
}