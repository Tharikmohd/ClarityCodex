using Claritycodex.Data;
using Claritycodex.Interfaces.Repositories;
using Claritycodex.Models;
using Microsoft.EntityFrameworkCore;

namespace Claritycodex.Repositories
{
    public class LeaveRequestRepository : ILeaveRequestRepository
    {
        private readonly AppDbContext appdb;
        public LeaveRequestRepository(AppDbContext dbcontext)
        {
            appdb = dbcontext;
            
        }
        public async Task AddAsync(LeaveRequest leaveRequest)
        {
           await appdb.leaveRequests.AddAsync(leaveRequest);
            await appdb.SaveChangesAsync();
        }

        public async Task<List<LeaveRequest>> GetAllAsync()
        {
            return await appdb.leaveRequests.Include(a => a.Student)
                                .OrderByDescending(a => a.RequestDate).ToListAsync();
        }

        public async Task<LeaveRequest?> GetByIdAsync(int id)
        {
            return await appdb.leaveRequests.FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<LeaveRequest?> GetByParentUserIdAndLeaveIdAsync(int userid, int id)
        {
            return await appdb.leaveRequests.Include(a => a.Student).Where(a => a.Student.ParentStudents
                    .Any(ps => ps.Parent.UserId == userid)).FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<List<LeaveRequest>> GetByParentUserIdAsync(int userid)
        {
            return await appdb.leaveRequests .Include(a => a.Student).Where(a => a.Student.ParentStudents
            .Any(ps => ps.Parent.UserId == userid)).OrderByDescending(a => a.RequestDate) .ToListAsync();
        }

        public async Task<Student?> GetStudentByCodeAsync(string studentcode)
        {
            return await appdb.student.FirstOrDefaultAsync(s => s.StudentCode == studentcode);
        }

        public async Task<bool> IsStudentLinkedToParentAsync(int userid, int studentid)
        {
            return await appdb.parentstudent.AnyAsync(ps => ps.Parent.UserId == userid && ps.StudentId == studentid);
        }

        public async Task UpdateAsync(LeaveRequest leaveRequest)
        {
             appdb.leaveRequests.Update(leaveRequest);
            await appdb.SaveChangesAsync();

        }
    }
}
