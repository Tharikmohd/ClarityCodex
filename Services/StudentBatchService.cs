
using Claritycodex.DTOs.StudentBatch;
using Claritycodex.Interfaces.Repositories;
using Claritycodex.Interfaces.Services;
using Claritycodex.Models;

namespace Claritycodex.Services
{
    public class StudentBatchService : IStudentBatchService
    {
        private readonly IStudentBatchRepository batchrepo;

        public StudentBatchService(IStudentBatchRepository repo)
        {
            batchrepo = repo;
        }

        // ASSIGN STUDENT TO BATCH
        public async Task<StudentBatchResponseDto> AssignStudentAsync(StudentBatchCreateDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.StudentCode))
            {
                return new StudentBatchResponseDto
                {
                    success = false,
                    message = "Student code is required"
                };
            }

            if (string.IsNullOrWhiteSpace(dto.BatchCode))
            {
                return new StudentBatchResponseDto
                {
                    success = false,
                    message = "Batch code is required"
                };
            }

            if (dto.AssignedDate == default)
            {
                return new StudentBatchResponseDto
                {
                    success = false,
                    message = "Assignment date is required"
                };
            }

            var student = await batchrepo.GetStudentByCodeAsync(dto.StudentCode.Trim());

            if (student == null)
            {
                return new StudentBatchResponseDto
                {
                    success = false,
                    message = "Student not found"
                };
            }

            if (!student.IsActive)
            {
                return new StudentBatchResponseDto
                {
                    success = false,
                    message = "Cannot assign inactive student"
                };
            }

            var batch = await batchrepo.GetBatchByCodeAsync(
                dto.BatchCode.Trim());

            if (batch == null)
            {
                return new StudentBatchResponseDto
                {
                    success = false,
                    message = "Batch not found"
                };
            }

            if (!batch.IsActive)
            {
                return new StudentBatchResponseDto
                {
                    success = false,
                    message = "Cannot assign student to inactive batch"
                };
            }

            var existingAssignment =await batchrepo.GetByStudentAndBatchAsync(student.Id, batch.Id);

            if (existingAssignment != null)
            {
                return new StudentBatchResponseDto
                {
                    success = false,
                    message = "Student is already assigned to this batch"
                };
            }

            var batchAssignments = await batchrepo.GetByBatchIdAsync(batch.Id);

            int activeStudents = batchAssignments.Count(a => a.IsActive);

            if (activeStudents >= batch.Capacity)
            {
                return new StudentBatchResponseDto
                {
                    success = false,
                    message = "Batch capacity is full"
                };
            }

            var assignment = new StudentBatch
            {
                StudentId = student.Id,
                BatchId = batch.Id,
                AssignedDate = dto.AssignedDate,
                Remarks = dto.Remarks?.Trim(),
                IsActive = true
            };

            await batchrepo.AddAsync(assignment);

            return new StudentBatchResponseDto
            {
                success = true,
                message = "Student assigned to batch successfully",
                assignment_details = MapBatch(assignment, student, batch)
            };
        }

        // GET ALL ASSIGNMENTS
        public async Task<StudentBatchResponseDto> GetAllAssignmentsAsync()
        {
            var assignments = await batchrepo.GetAllAsync();

            return new StudentBatchResponseDto
            {
                success = true,
                message = assignments.Any()
                    ? "Assignments retrieved successfully"
                    : "No assignments found",

                assignments = assignments.Select(a =>
                    MapBatch(a, a.Student, a.ClassBatch)).ToList()
            };
        }

        // GET STUDENT ASSIGNMENTS
        public async Task<StudentBatchResponseDto> GetStudentAssignmentsAsync(string studentCode)
        {
            if (string.IsNullOrWhiteSpace(studentCode))
            {
                return new StudentBatchResponseDto
                {
                    success = false,
                    message = "Student code is required"
                };
            }

            var student = await batchrepo.GetStudentByCodeAsync(studentCode.Trim());

            if (student == null)
            {
                return new StudentBatchResponseDto
                {
                    success = false,
                    message = "Student not found"
                };
            }

            var assignments =
                await batchrepo.GetByStudentIdAsync(student.Id);

            return new StudentBatchResponseDto
            {
                success = true,
                message = assignments.Any()
                    ? "Student assignments retrieved successfully"
                    : "No assignments found for this student",

                assignments = assignments.Select(a =>
                    MapBatch(a, a.Student, a.ClassBatch)).ToList()
            };
        }

        // GET BATCH ASSIGNMENTS
        public async Task<StudentBatchResponseDto> GetBatchAssignmentsAsync(string batchCode)
        {
            if (string.IsNullOrWhiteSpace(batchCode))
            {
                return new StudentBatchResponseDto
                {
                    success = false,
                    message = "Batch code is required"
                };
            }

            var batch = await batchrepo.GetBatchByCodeAsync(batchCode.Trim());

            if (batch == null)
            {
                return new StudentBatchResponseDto
                {
                    success = false,
                    message = "Batch not found"
                };
            }

            var assignments = await batchrepo.GetByBatchIdAsync(batch.Id);

            return new StudentBatchResponseDto
            {
                success = true,
                message = assignments.Any()
                    ? "Batch assignments retrieved successfully"
                    : "No students assigned to this batch",

                assignments = assignments.Select(a =>
                    MapBatch(a, a.Student, a.ClassBatch)).ToList()
            };
        }

        // REMOVE STUDENT FROM BATCH
        public async Task<StudentBatchResponseDto> RemoveStudentFromBatchAsync(string studentCode, string batchCode)
        {
            if (string.IsNullOrWhiteSpace(studentCode) ||
                string.IsNullOrWhiteSpace(batchCode))
            {
                return new StudentBatchResponseDto
                {
                    success = false,
                    message = "Student code and batch code are required"
                };
            }

            var student = await batchrepo.GetStudentByCodeAsync(studentCode.Trim());

            if (student == null)
            {
                return new StudentBatchResponseDto
                {
                    success = false,
                    message = "Student not found"
                };
            }

            var batch = await batchrepo.GetBatchByCodeAsync(batchCode.Trim());

            if (batch == null)
            {
                return new StudentBatchResponseDto
                {
                    success = false,
                    message = "Batch not found"
                };
            }

            var assignment = await batchrepo.GetByStudentAndBatchAsync(
                    student.Id, batch.Id);

            if (assignment == null)
            {
                return new StudentBatchResponseDto
                {
                    success = false,
                    message = "Active assignment not found"
                };
            }

            assignment.IsActive = false;
            assignment.EndDate = DateOnly.FromDateTime(DateTime.Today);

            await batchrepo.UpdateAsync(assignment);

            return new StudentBatchResponseDto
            {
                success = true,
                message = "Student removed from batch successfully",
                assignment_details = MapBatch(assignment, student, batch)
            };
        }

        // DTO MAPPING
        private static StudentBatchDto MapBatch(StudentBatch assignment,Student student,ClassBatch batch)
        {
            return new StudentBatchDto
            {
                Id = assignment.Id,
                StudentCode = student.StudentCode,
                StudentName = student.Name,
                BatchCode = batch.BatchCode,
                ClassName = batch.ClassName,
                BatchName = batch.BatchName,
                AssignedDate = assignment.AssignedDate,
                EndDate = assignment.EndDate,
                IsActive = assignment.IsActive,
                Remarks = assignment.Remarks
            };
        }
    }
}
