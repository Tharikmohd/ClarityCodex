using Claritycodex.Data;
using Claritycodex.Interfaces.Repositories;
using Claritycodex.Models;
using Microsoft.EntityFrameworkCore;

namespace Claritycodex.Repositories
{
    public class ClassBatchRepository : IClassBatchRepository
    {
        private readonly AppDbContext appdb;

        public ClassBatchRepository(AppDbContext db)
        {
            appdb = db;
        }

        public async Task AddAsync(ClassBatch batch)
        {
            await appdb.classbatch.AddAsync(batch);
            await appdb.SaveChangesAsync();
        }

        public async Task<List<ClassBatch>> GetAllAsync()
        {
            return await appdb.classbatch.Include(cb => cb.Staff).ToListAsync();
        }

        public async Task<ClassBatch?> GetByCodeAsync(string batchcode)
        {
            return await appdb.classbatch.Include(cb => cb.Staff).FirstOrDefaultAsync(cb => cb.BatchCode == batchcode);
        }

        public async Task<ClassBatch?> GetByIdAsync(int id)
        {
            return await appdb.classbatch.Include(cb => cb.Staff).FirstOrDefaultAsync(cb => cb.Id == id);
        }

        public async Task UpdateAsync(ClassBatch batch)
        {
            appdb.classbatch.Update(batch);
            await appdb.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(ClassBatch batch)
        {
            appdb.classbatch.Remove(batch);
            await appdb.SaveChangesAsync();

            return true;
        }

        public async Task<Staff?> GetStaffByIdAsync(int staffId)
        {
            return await appdb.staff.FirstOrDefaultAsync(s => s.Id == staffId);
        }
    }
}