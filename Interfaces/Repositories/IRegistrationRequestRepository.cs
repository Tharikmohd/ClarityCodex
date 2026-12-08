
using Claritycodex.Models;

namespace Claritycodex.Interfaces.Repositories
{
    public interface IRegistrationRequestRepository
    {
        Task AddAsync(RegistrationRequest request);

        Task<RegistrationRequest?> GetByIdAsync(int id);

        Task<RegistrationRequest?> GetByEmailAsync(string email);

        Task<RegistrationRequest?> GetByUsernameAsync(string username);

        Task<List<RegistrationRequest>> GetPendingRequestsAsync();

        Task UpdateAsync(RegistrationRequest request);
        Task<List<RegistrationRequest>> GetRegistrationHistoryAsync();
    }
}