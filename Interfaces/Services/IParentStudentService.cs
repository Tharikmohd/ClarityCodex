using Claritycodex.DTOs.ParentStudent;

namespace Claritycodex.Interfaces.Services
{
    public interface IParentStudentService
    {
        Task<ParentStudentResponseDto> LinkParentStudentAsync(ParentStudentCreateDto dto);
        Task<ParentStudentResponseDto> GetStudentsByParentCodeAsync(string parentcode);
        Task<ParentStudentResponseDto> GetParentByStudentCodeAsync(string studentcode);
        Task<ParentStudentResponseDto> DeleteLinkStudentParent(string studentcode, string parentcode);
    }
}
