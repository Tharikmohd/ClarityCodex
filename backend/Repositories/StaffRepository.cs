using Claritycodex.Data;
using Claritycodex.Interfaces.Repositories;
using Claritycodex.Models;
using Microsoft.EntityFrameworkCore;

namespace Claritycodex.Repositories
{
    public class StaffRepository : IStaffRepository
    {
        private readonly AppDbContext appdb;

        public StaffRepository(AppDbContext db)
        {
            appdb = db;
        }

        public async Task AddAsync(Staff staff)
        {
            await appdb.staff.AddAsync(staff);
            await appdb.SaveChangesAsync();
        }

        public async Task<List<Staff>> GetAllAsync()
        {
            return await appdb.staff.Include(s => s.User).ToListAsync();
        }

        public async Task<Staff?> GetByStaffCodeAsync(string staffcode)
        {
            return await appdb.staff.Include(s => s.User).FirstOrDefaultAsync(s => s.StaffCode == staffcode);
        }

        public async Task<Staff?> GetByIdAsync(int id)
        {
            return await appdb.staff.Include(s => s.User).FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task UpdateAsync(Staff staff)
        {
            appdb.staff.Update(staff);
            await appdb.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(Staff staff)
        {
            appdb.staff.Remove(staff);
            await appdb.SaveChangesAsync();
            return true;
        }
    }
}