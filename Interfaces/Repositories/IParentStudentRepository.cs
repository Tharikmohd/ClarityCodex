using Claritycodex.Models;

namespace Claritycodex.Interfaces.Repositories
{
    public interface IParentStudentRepository
    {
        Task<Parent?> GetParentByCodeAsync(string parentcode);

        Task<Student?> GetStudentByCodeAsync(string studentcode);

        Task AddAsync(ParentStudent parentstudent);
        Task<bool> IsAlreadyLinkedAsync(int parentId, int studentId);
        Task<Parent?> GetParentWithStudentsAsync(string parentcode);
        Task<Student?> GetStudentWithParentsAsync(string studentcode);
        Task<ParentStudent?> GetLinkAsync(string parentcode, string studentcode);

        Task DeleteLinkAsync(ParentStudent parentstudent);
    }
}
