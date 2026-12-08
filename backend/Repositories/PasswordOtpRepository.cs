using Claritycodex.Data;
using Claritycodex.Interfaces.Repositories;
using Claritycodex.Models;
using Microsoft.EntityFrameworkCore;

namespace Claritycodex.Repositories
{
    public class PasswordOtpRepository : IPasswordOtpRepository
    {
        private readonly AppDbContext context;

        public PasswordOtpRepository(AppDbContext db)
        {
            context = db;
        }

        public async Task AddAsync(PasswordOtp otp)
        {
            await context.passwordOtps.AddAsync(otp);
            await context.SaveChangesAsync();
        }

        public async Task<PasswordOtp?> GetLatestOtpAsync(int userId,string purpose)
        {
            return await context.passwordOtps.Where(o => o.UserId == userId && o.Purpose == purpose)
                .OrderByDescending(o => o.CreatedAt).FirstOrDefaultAsync();
        }

        public async Task UpdateAsync(PasswordOtp otp)
        {
            context.passwordOtps.Update(otp);
            await context.SaveChangesAsync();
        }

        public async Task InvalidatePreviousOtpsAsync(int userId,string purpose)
        {
            var previousOtps = await context.passwordOtps.Where(o => o.UserId == userId &&
                            o.Purpose == purpose && !o.IsUsed).ToListAsync();

            foreach (var otp in previousOtps)
            {
                otp.IsUsed = true;
            }

            await context.SaveChangesAsync();
        }
    }
}