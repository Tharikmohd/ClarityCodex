using Claritycodex.Data;
using Claritycodex.Interfaces.Repositories;
using Claritycodex.Models;
using Microsoft.EntityFrameworkCore;

namespace Claritycodex.Repositories
{
    public class ParentStudentRepository : IParentStudentRepository
    {
        private readonly AppDbContext appdb;
        public ParentStudentRepository(AppDbContext dbContext)
        {
            appdb = dbContext;   
        }
        public async Task AddAsync(ParentStudent parentstudent)
        {
            await appdb.parentstudent.AddAsync(parentstudent);
            await appdb.SaveChangesAsync();
        }

        public async Task DeleteLinkAsync(ParentStudent parentstudent)
        {
             appdb.parentstudent.Remove(parentstudent);
            await appdb.SaveChangesAsync();

        }

        public async Task<ParentStudent?> GetLinkAsync(string parentcode, string studentcode)
        {
            return await appdb.parentstudent.Include(ps => ps.Parent).Include(sp => sp.Student)
                    .FirstOrDefaultAsync(ps => ps.Student.StudentCode == studentcode && ps.Parent.ParentCode == parentcode);
        }

        public async Task<Parent?> GetParentByCodeAsync(string parentcode)
        {
            return await appdb.parent.FirstOrDefaultAsync(p => p.ParentCode == parentcode);
        }

        public async Task<Parent?> GetParentWithStudentsAsync(string parentcode)
        {
            return await appdb.parent.Include(p => p.ParentStudents)
                    .ThenInclude(ps => ps.Student).FirstOrDefaultAsync(p => p.ParentCode == parentcode);
        }

        public async Task<Student?> GetStudentByCodeAsync(string studentcode)
        {
            return await appdb.student.FirstOrDefaultAsync(s => s.StudentCode == studentcode);
        }

        public async Task<Student?> GetStudentWithParentsAsync(string studentcode)
        {
            return await appdb.student.Include(s => s.ParentStudents).ThenInclude(ps => ps.Parent)
                .FirstOrDefaultAsync(s => s.StudentCode == studentcode);
        }

        public async Task<bool> IsAlreadyLinkedAsync(int parentId, int studentId)
        {
            return await appdb.parentstudent.AnyAsync(ps => ps.ParentId == parentId && ps.StudentId == studentId);
        }
    }
}
