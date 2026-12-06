using Claritycodex.DTOs.Auth;
using Claritycodex.DTOs.TeacherRemark;
using Claritycodex.Interfaces.Repositories;
using Claritycodex.Interfaces.Services;
using Claritycodex.Models;

namespace Claritycodex.Services
{
    public class TeacherRemarkService : ITeacherRemarkService
    {
        private readonly ITeacherRemarkRepository remarkRepo;
        private readonly IStudentRepository studentRepo;

        public TeacherRemarkService(
            ITeacherRemarkRepository repo,
            IStudentRepository srepo)
        {
            remarkRepo = repo;
            studentRepo = srepo;
        }

        public async Task<AuthResponseDto> CreateRemarkAsync(int userId,string role,TeacherRemarkCreateDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Remark))
            {
                return new AuthResponseDto
                {
                    success = false,
                    message = "Teacher remark is required"
                };
            }

            Student? student = null;

            if (role == "admin")
            {
                student = await studentRepo.GetByStudentid(dto.StudentId);
            }
            else if (role == "staff")
            {
                student = await studentRepo.GetStudentByIdForStaffAsync(
                    dto.StudentId,
                    userId);
            }
            else
            {
                return new AuthResponseDto
                {
                    success = false,
                    message = "You are not authorized to add teacher remarks"
                };
            }

            if (student == null || !student.IsActive)
            {
                return new AuthResponseDto
                {
                    success = false,
                    message = "Active student not found"
                };
            }

            var remark = new TeacherRemark
            {
                StudentId = dto.StudentId,
                Remark = dto.Remark.Trim(),
                CreatedBy = userId,
                Month = dto.Month,
                Year = dto.Year,
                CreatedAt = DateTime.Now
            };

            await remarkRepo.AddAsync(remark);

            return new AuthResponseDto
            {
                success = true,
                message = "Teacher remark added successfully"
            };
        }

        public async Task<List<TeacherRemarkDto>> GetByStudentAndMonthAsync(int userId,string role,int studentId,int month,int year)
        {
            Student? student = null;

            if (role == "admin")
            {
                student = await studentRepo.GetByStudentid(studentId);
            }
            else if (role == "staff")
            {
                student = await studentRepo.GetStudentByIdForStaffAsync(
                    studentId,
                    userId);
            }

            if (student == null)
                return new List<TeacherRemarkDto>();

            var remarks = await remarkRepo.GetByStudentAndMonthAsync(
                studentId, month, year);

            return remarks.Select(r => new TeacherRemarkDto
            {
                Id = r.Id,
                StudentId = r.StudentId,
                StudentName = student.Name,
                Remark = r.Remark,
                CreatedBy = r.CreatedBy,
                Month = r.Month,
                Year = r.Year,
                CreatedAt = r.CreatedAt
            }).ToList();
        }
    }
}