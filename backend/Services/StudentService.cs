
using Claritycodex.DTOs.ParentStudent;
using Claritycodex.DTOs.Student;
using Claritycodex.Interfaces.Repositories;
using Claritycodex.Interfaces.Services;
using Claritycodex.Models;

namespace Claritycodex.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository stdrepo;

        public StudentService(IStudentRepository repo)
        {
            stdrepo = repo;
        }

        // CREATE STUDENT
        public async Task<StudentResponseDto> CreateStudentAsync(StudentCreateDto dto)
        {
            var student = new Student
            {
                Name = dto.Name,
                Gender = dto.Gender,
                Class = dto.Class,
                SchoolName = dto.SchoolName,
                Board = dto.Board,
                Admissiondate = dto.AdmissionDate,
                StudentCode = "TMP" + Guid.NewGuid().ToString("N")[..7],
                Admissionno = "TMP" + Guid.NewGuid().ToString("N"),
                IsActive = true
            };

            await stdrepo.AddAsync(student);

            student.Admissionno = "CCAD-" + student.Id.ToString("D3");
            student.StudentCode = "STD-" + student.Id.ToString("D3");

            await stdrepo.UpdateAsync(student);

            return new StudentResponseDto
            {
                success = true,
                message = "Student details saved successfully",
                name = student.Name,
                student_code = student.StudentCode,
                admission_no = student.Admissionno
            };
        }

        // DELETE STUDENT
        public async Task<StudentResponseDto> DeleteStudentAsync(
            string studentcode, int userId, bool isAdmin)
        {
            bool delete;

            if (isAdmin)
            {
                delete = await stdrepo.DeleteStudent(studentcode);
            }
            else
            {
                delete = await stdrepo.DeleteStudentForStaffAsync(studentcode, userId);
            }

            if (!delete)
            {
                return new StudentResponseDto
                {
                    success = false,
                    message = $"Student {studentcode} not found or cannot be deleted"
                };
            }

            return new StudentResponseDto
            {
                success = true,
                message = $"Student {studentcode} has been deleted successfully"
            };
        }

        // GET ALL STUDENTS
        public async Task<StudentResponseDto> GetStudentAsync(int userId, bool isAdmin)
        {
            var students = isAdmin
                ? await stdrepo.GetAllStudentsAsync()
                : await stdrepo.GetStudentsByStaffUserIdAsync(userId);

            if (students == null || students.Count == 0)
            {
                return new StudentResponseDto
                {
                    success = false,
                    message = "No students found"
                };
            }

            return new StudentResponseDto
            {
                success = true,
                message = "Students data successfully retrieved",
                students = students.Select(s => new StudentDto
                {
                    Id = s.Id,
                    StudentCode = s.StudentCode,
                    Admissionno = s.Admissionno,
                    Name = s.Name,
                    Gender = s.Gender,
                    Class = s.Class,
                    SchoolName = s.SchoolName,
                    Board = s.Board,
                    AdmissionDate = s.Admissiondate,
                    IsActive = s.IsActive
                }).ToList()
            };
        }

        // GET STUDENT BY CODE
        public async Task<StudentResponseDto> GetStudentByCodeAsync(
            string studentcode, int userId, bool isAdmin)
        {
            var student = isAdmin
                ? await stdrepo.GetByStudentcodeAsync(studentcode)
                : await stdrepo.GetStudentByCodeForStaffAsync(studentcode, userId);

            if (student == null)
            {
                return new StudentResponseDto
                {
                    success = false,
                    message = $"Student {studentcode} not found"
                };
            }

            return new StudentResponseDto
            {
                success = true,
                message = "Student data successfully retrieved",
                student = new StudentDto
                {
                    Id = student.Id,
                    StudentCode = student.StudentCode,
                    Admissionno = student.Admissionno,
                    Name = student.Name,
                    Gender = student.Gender,
                    Class = student.Class,
                    SchoolName = student.SchoolName,
                    Board = student.Board,
                    AdmissionDate = student.Admissiondate,
                    IsActive = student.IsActive,

                    Parents = student.ParentStudents.Select(sp => new StudentParentDto
                    {
                        Id = sp.Parent.Id,
                        ParentCode = sp.Parent.ParentCode,
                        FullName = sp.Parent.FullName
                    }).ToList()
                }
            };
        }

        // UPDATE STUDENT STATUS
        public async Task<StudentResponseDto> UpdateStudentStatusAsync(
            string studentcode, StudentStatusDto dto, int userId, bool isAdmin)
        {
            var student = isAdmin
                ? await stdrepo.GetStudentWithUserAsync(studentcode)
                : await stdrepo.GetStudentWithUserForStaffAsync(studentcode, userId);

            if (student == null)
            {
                return new StudentResponseDto
                {
                    success = false,
                    message = $"Student {studentcode} not found"
                };
            }

            student.IsActive = dto.IsActive;

            await stdrepo.UpdateAsync(student);

            return new StudentResponseDto
            {
                success = true,
                message = dto.IsActive
                    ? "Student activated successfully"
                    : "Student deactivated successfully",
                student_code = student.StudentCode,
                name = student.Name
            };
        }
    }
}
