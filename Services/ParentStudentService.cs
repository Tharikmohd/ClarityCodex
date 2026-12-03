using Claritycodex.DTOs.Parent;
using Claritycodex.DTOs.ParentStudent;
using Claritycodex.DTOs.Student;
using Claritycodex.Interfaces.Repositories;
using Claritycodex.Interfaces.Services;
using Claritycodex.Models;

namespace Claritycodex.Services
{
    public class ParentStudentService : IParentStudentService
    {
        private readonly IParentStudentRepository pstdrepo;

        public ParentStudentService(IParentStudentRepository stdrepo)
        {
            pstdrepo = stdrepo;
            
        }

        public async Task<ParentStudentResponseDto> DeleteLinkStudentParent(string studentcode, string parentcode)
        {
            var stdprt = await pstdrepo.GetLinkAsync(studentcode, parentcode);
            if (stdprt == null)
            {
                return new ParentStudentResponseDto
                {
                    success = false,
                    message = "No Parents Linked to Students"
                };
            }

            await pstdrepo.DeleteLinkAsync(stdprt);

            return new ParentStudentResponseDto
            {
                success = true,
                message = "Parent and Student Unlinked Successfully"
            };
        }

        public async Task<ParentStudentResponseDto> GetParentByStudentCodeAsync(string studentcode)
        {
            var student = await pstdrepo.GetStudentWithParentsAsync(studentcode);
            if(student == null)
            {
                return new ParentStudentResponseDto
                {
                    success = false,
                    message = $"Student Code {studentcode} not found"
                };
            }

            if (student.ParentStudents == null || !student.ParentStudents.Any())
            {
                return new ParentStudentResponseDto
                {
                    success = false,
                    message = "No Parent Linked to Student"
                };
            }

            return new ParentStudentResponseDto
            {
                success = true,
                message = "Linked Parents retrieved successfully",

                parents = student.ParentStudents.Select(sp => new ParentDto
                {
                    Id = sp.Parent.Id,
                    ParentCode = sp.Parent.ParentCode,
                    FullName = sp.Parent.FullName,
                    Address = sp.Parent.Address,
                    Mobileno = sp.Parent.Mobileno,
                    IsActive = sp.Parent.IsActive

                }).ToList()
            };
        }

        public async Task<ParentStudentResponseDto> GetStudentsByParentCodeAsync(string parentcode)
        {
            var parent = await pstdrepo.GetParentWithStudentsAsync(parentcode);

            if (parent == null)
            {
                return new ParentStudentResponseDto
                {
                    success = false,
                    message = $"Parent {parentcode} not found"
                };
            }

            if (parent.ParentStudents == null || !parent.ParentStudents.Any())
            {
                return new ParentStudentResponseDto
                {
                    success = false,
                    message = $"No students linked to parent {parentcode}"
                };
            }

            return new ParentStudentResponseDto
            {
                success = true,
                message = "Linked students retrieved successfully",

                students = parent.ParentStudents.Select(ps => new StudentDto
                {
                    Id = ps.Student.Id,
                    StudentCode = ps.Student.StudentCode,
                    Admissionno = ps.Student.Admissionno,
                    Name = ps.Student.Name,
                    Gender = ps.Student.Gender,
                    Class = ps.Student.Class,
                    SchoolName = ps.Student.SchoolName,
                    Board = ps.Student.Board,
                    AdmissionDate = ps.Student.Admissiondate,
                    IsActive = ps.Student.IsActive
                }).ToList()
            };
        }

        public async Task<ParentStudentResponseDto> LinkParentStudentAsync(ParentStudentCreateDto dto)
        {
            var parent = await pstdrepo.GetParentByCodeAsync(dto.ParentCode);
            if(parent == null)
            {
                return new ParentStudentResponseDto
                {
                    success = false,
                    message = $"Parent  {dto.ParentCode} not found"
                };
            }

            var student = await pstdrepo.GetStudentByCodeAsync(dto.StudentCode);
            if (student == null)
            {
                return new ParentStudentResponseDto
                {
                    success = false,
                    message = $"Student {dto.StudentCode} not found"
                };
            }

            var alreadylinked = await pstdrepo.IsAlreadyLinkedAsync(parent.Id, student.Id);
            if(alreadylinked)
            {
                return new ParentStudentResponseDto
                {
                    success = false,
                    message = "This parent and student already linked"
                };
            }

            var parentstudent = new ParentStudent
            {
                ParentId = parent.Id,
                StudentId = student.Id
            };

            await pstdrepo.AddAsync(parentstudent);

            return new ParentStudentResponseDto
            {
                success = true,
                message = "Parent and Student Linked Successfully",
                name = student.Name,
                student_code = student.StudentCode

            };

        }
    }
}
