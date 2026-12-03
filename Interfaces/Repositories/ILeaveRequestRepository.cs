using Claritycodex.Models;

namespace Claritycodex.Interfaces.Repositories
{
    public interface ILeaveRequestRepository
    {
        Task<Student?> GetStudentByCodeAsync(string studentcode);

        Task<bool> IsStudentLinkedToParentAsync(int userid, int studentid);

        Task AddAsync(LeaveRequest leaveRequest);

        Task<List<LeaveRequest>> GetAllAsync();

        Task<List<LeaveRequest>> GetByParentUserIdAsync(int userid);

        Task<LeaveRequest?> GetByIdAsync(int id);

        Task UpdateAsync(LeaveRequest leaveRequest);
        Task<LeaveRequest?> GetByParentUserIdAndLeaveIdAsync(int userid, int id);
    }
}