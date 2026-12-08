using Claritycodex.DTOs.ClassBatch;

namespace Claritycodex.Interfaces.Services
{
    public interface IClassBatchService
    {
        Task<ClassBatchResponseDto> CreateBatchAsync(ClassBatchCreateDto dto);

        Task<ClassBatchResponseDto> GetAllBatchesAsync();

        Task<ClassBatchResponseDto> GetBatchByCodeAsync(string batchcode);

        Task<ClassBatchResponseDto> UpdateBatchAsync(
            string batchcode, ClassBatchUpdateDto dto);

        Task<ClassBatchResponseDto> UpdateBatchStatusAsync(
            string batchcode, ClassBatchStatusUpdateDto dto);

        Task<ClassBatchResponseDto> DeleteBatchAsync(string batchcode);
    }
}