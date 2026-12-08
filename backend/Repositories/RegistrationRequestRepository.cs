
using Claritycodex.Data;
using Claritycodex.Interfaces.Repositories;
using Claritycodex.Models;
using Microsoft.EntityFrameworkCore;

namespace Claritycodex.Repositories
{
    public class RegistrationRequestRepository : IRegistrationRequestRepository
    {
        private readonly AppDbContext appdb;

        public RegistrationRequestRepository(AppDbContext dbcontext)
        {
            appdb = dbcontext;
        }

        public async Task AddAsync(RegistrationRequest request)
        {
            await appdb.registrationRequests.AddAsync(request);
            await appdb.SaveChangesAsync();
        }

        public async Task<RegistrationRequest?> GetByIdAsync(int id)
        {
            return await appdb.registrationRequests
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<RegistrationRequest?> GetByEmailAsync(string email)
        {
            return await appdb.registrationRequests.Where(x =>
                    x.Email.ToLower() == email.ToLower() &&
                    !x.IsApproved &&
                    !x.IsRejected).OrderByDescending(x => x.CreatedAt).FirstOrDefaultAsync();
        }

        public async Task<RegistrationRequest?> GetByUsernameAsync(string username)
        {
            return await appdb.registrationRequests.Where(x =>
                    x.Username.ToLower() == username.ToLower() &&
                    !x.IsApproved &&
                    !x.IsRejected).OrderByDescending(x => x.CreatedAt).FirstOrDefaultAsync();
        }

        public async Task<List<RegistrationRequest>> GetPendingRequestsAsync()
        {
            return await appdb.registrationRequests
                .Where(x => !x.IsApproved && !x.IsRejected)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();
        }

        public async Task UpdateAsync(RegistrationRequest request)
        {
            appdb.registrationRequests.Update(request);
            await appdb.SaveChangesAsync();
        }

        public async Task<List<RegistrationRequest>> GetRegistrationHistoryAsync()
        {
            return await appdb.registrationRequests
                .Where(x => x.IsApproved || x.IsRejected)
                .OrderByDescending(x => x.ApprovedAt ?? x.RejectedAt)
                .ToListAsync();
        }
    }
}
