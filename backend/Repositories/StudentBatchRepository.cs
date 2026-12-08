
using Claritycodex.Data;
using Claritycodex.Interfaces.Repositories;
using Claritycodex.Models;
using Microsoft.EntityFrameworkCore;

namespace Claritycodex.Repositories
{
    public class StudentBatchRepository : IStudentBatchRepository
    {
        private readonly AppDbContext appdb;

        public StudentBatchRepository(AppDbContext db)
        {
            appdb = db;
        }

        // ADD ASSIGNMENT
        public async Task AddAsync(StudentBatch assignment)
        {
            await appdb.studentbatch.AddAsync(assignment);
            await appdb.SaveChangesAsync();
        }

        // GET ALL ASSIGNMENTS
        public async Task<List<StudentBatch>> GetAllAsync()
        {
            return await appdb.studentbatch.Include(sb => sb.Student).Include(sb => sb.ClassBatch)
                                                        .ToListAsync();
        }

        // GET ASSIGNMENT BY ID
        public async Task<StudentBatch?> GetByIdAsync(int id)
        {
            return await appdb.studentbatch.Include(sb => sb.Student).Include(sb => sb.ClassBatch)
                                                .FirstOrDefaultAsync(sb => sb.Id == id);
        }

        // GET ACTIVE ASSIGNMENT BY STUDENT AND BATCH
        public async Task<StudentBatch?> GetByStudentAndBatchAsync(
            int studentId, int batchId)
        {
            return await appdb.studentbatch.FirstOrDefaultAsync(sb =>sb.StudentId == studentId &&
                                                        sb.BatchId == batchId &&sb.IsActive);
        }

        // GET ASSIGNMENTS BY STUDENT
        public async Task<List<StudentBatch>> GetByStudentIdAsync(int studentId)
        {
            return await appdb.studentbatch.Include(sb => sb.Student).Include(sb => sb.ClassBatch).Where(sb => sb.StudentId == studentId)
                                        .ToListAsync();
        }

        // GET ASSIGNMENTS BY BATCH
        public async Task<List<StudentBatch>> GetByBatchIdAsync(int batchId)
        {
            return await appdb.studentbatch.Include(sb => sb.Student).Include(sb => sb.ClassBatch).Where(sb => sb.BatchId == batchId)
                                        .ToListAsync();
        }

        // UPDATE ASSIGNMENT
        public async Task UpdateAsync(StudentBatch assignment)
        {
            appdb.studentbatch.Update(assignment);
            await appdb.SaveChangesAsync();
        }

        // GET STUDENT BY CODE
        public async Task<Student?> GetStudentByCodeAsync(string studentCode)
        {
            return await appdb.student.FirstOrDefaultAsync(s => s.StudentCode == studentCode);
        }

        // GET BATCH BY CODE
        public async Task<ClassBatch?> GetBatchByCodeAsync(string batchCode)
        {
            return await appdb.classbatch.FirstOrDefaultAsync(b => b.BatchCode == batchCode);
        }
    }
}
