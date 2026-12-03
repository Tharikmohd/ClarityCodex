
using Claritycodex.DTOs.StudentBatch;

namespace Claritycodex.Interfaces.Services
{
    public interface IStudentBatchService
    {
        Task<StudentBatchResponseDto> AssignStudentAsync(StudentBatchCreateDto dto);

        Task<StudentBatchResponseDto> GetAllAssignmentsAsync();

        Task<StudentBatchResponseDto> GetStudentAssignmentsAsync(string studentCode);

        Task<StudentBatchResponseDto> GetBatchAssignmentsAsync(string batchCode);

        Task<StudentBatchResponseDto> RemoveStudentFromBatchAsync(string studentCode, string batchCode);
    }
}
