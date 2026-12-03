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

        public async Task<StudentResponseDto> DeleteStudentAsync(string studentcode)
        {
            var delete = await stdrepo.DeleteStudent(studentcode);

            if (!delete)
            {
                return new StudentResponseDto
                {
                    success = false,
                    message = $"Student {studentcode} not found or cannot be deleted because parent links exist"
                };
            }

            return new StudentResponseDto
            {
                success = true,
                message = $"Student {studentcode} has been deleted successfully"
            };
        }

        public async Task<StudentResponseDto> GetStudentAsync()
        {
            var students = await stdrepo.GetAllStudentsAsync();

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
                    IsActive = s.IsActive,
                    
                }).ToList()
            };
        }

        public async Task<StudentResponseDto> GetStudentByCodeAsync(string studentcode)
        {
            var student = await stdrepo.GetByStudentcodeAsync(studentcode);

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

        public async Task<StudentResponseDto> UpdateStudentStatusAsync(string studentcode, StudentStatusDto dto)
        {
            var student = await stdrepo.GetStudentWithUserAsync(studentcode);

            if(student == null)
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