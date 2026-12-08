using Claritycodex.DTOs.ClassBatch;
using Claritycodex.Interfaces.Repositories;
using Claritycodex.Interfaces.Services;
using Claritycodex.Models;

namespace Claritycodex.Services
{
    public class ClassBatchService : IClassBatchService
    {
        private readonly IClassBatchRepository batchrepo;

        public ClassBatchService(IClassBatchRepository repo)
        {
            batchrepo = repo;
        }

        // CREATE BATCH
        public async Task<ClassBatchResponseDto> CreateBatchAsync(ClassBatchCreateDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.ClassName))
            {
                return new ClassBatchResponseDto
                {
                    success = false,
                    message = "Class name is required"
                };
            }

            if (string.IsNullOrWhiteSpace(dto.AcademicYear))
            {
                return new ClassBatchResponseDto
                {
                    success = false,
                    message = "Academic year is required"
                };
            }

            if (dto.Capacity <= 0)
            {
                return new ClassBatchResponseDto
                {
                    success = false,
                    message = "Capacity must be greater than zero"
                };
            }

            Staff? assignedStaff = null;

            if (dto.StaffId.HasValue)
            {
                assignedStaff = await batchrepo.GetStaffByIdAsync(dto.StaffId.Value);

                if (assignedStaff == null)
                {
                    return new ClassBatchResponseDto
                    {
                        success = false,
                        message = "Staff not found"
                    };
                }

                if (!assignedStaff.IsActive)
                {
                    return new ClassBatchResponseDto
                    {
                        success = false,
                        message = "Cannot assign inactive staff"
                    };
                }
            }

            var batch = new ClassBatch
            {
                BatchCode = "TMP-" + Guid.NewGuid().ToString("N")[..6],
                ClassName = dto.ClassName.Trim(),
                BatchName = dto.BatchName.Trim(),
                AcademicYear = dto.AcademicYear.Trim(),
                StaffId = dto.StaffId,
                Capacity = dto.Capacity
            };

            await batchrepo.AddAsync(batch);

            batch.BatchCode = "CLS-" + batch.Id.ToString("D3");

            await batchrepo.UpdateAsync(batch);

            return new ClassBatchResponseDto
            {
                success = true,
                message = "Batch created successfully",
                batch_details = MapBatch(batch)
            };
        }

        // GET ALL BATCHES

        public async Task<ClassBatchResponseDto> GetAllBatchesAsync()
        {
            var batches = await batchrepo.GetAllAsync();

            return new ClassBatchResponseDto
            {
                success = true,
                message = batches.Any()
                    ? "Batches retrieved successfully"
                    : "No batches found",

                batches = batches.Select(MapBatch).ToList()
            };
        }


        // GET BATCH BY CODE
        public async Task<ClassBatchResponseDto> GetBatchByCodeAsync(string batchcode)
        {
            var batch = await batchrepo.GetByCodeAsync(batchcode);

            if (batch == null)
            {
                return new ClassBatchResponseDto
                {
                    success = false,
                    message = "Batch not found"
                };
            }

            return new ClassBatchResponseDto
            {
                success = true,
                message = "Batch retrieved successfully",
                batch_details = MapBatch(batch)
            };
        }

        // UPDATE BATCH
        public async Task<ClassBatchResponseDto> UpdateBatchAsync(string batchcode, ClassBatchUpdateDto dto)
        {
            var batch = await batchrepo.GetByCodeAsync(batchcode);

            if (batch == null)
            {
                return new ClassBatchResponseDto
                {
                    success = false,
                    message = "Batch not found"
                };
            }

            if (string.IsNullOrWhiteSpace(dto.ClassName))
            {
                return new ClassBatchResponseDto
                {
                    success = false,
                    message = "Class name is required"
                };
            }

            if (string.IsNullOrWhiteSpace(dto.AcademicYear))
            {
                return new ClassBatchResponseDto
                {
                    success = false,
                    message = "Academic year is required"
                };
            }

            if (dto.Capacity <= 0)
            {
                return new ClassBatchResponseDto
                {
                    success = false,
                    message = "Capacity must be greater than zero"
                };
            }

            if (dto.StaffId.HasValue)
            {
                var assignedStaff = await batchrepo.GetStaffByIdAsync(dto.StaffId.Value);

                if (assignedStaff == null)
                {
                    return new ClassBatchResponseDto
                    {
                        success = false,
                        message = "Staff not found"
                    };
                }

                if (!assignedStaff.IsActive)
                {
                    return new ClassBatchResponseDto
                    {
                        success = false,
                        message = "Cannot assign inactive staff"
                    };
                }
            }

            batch.ClassName = dto.ClassName.Trim();
            batch.BatchName = dto.BatchName.Trim();
            batch.AcademicYear = dto.AcademicYear.Trim();
            batch.StaffId = dto.StaffId;
            batch.Capacity = dto.Capacity;

            await batchrepo.UpdateAsync(batch);

            return new ClassBatchResponseDto
            {
                success = true,
                message = "Batch updated successfully",
                batch_details = MapBatch(batch)
            };
        }

        // UPDATE BATCH STATUS
        public async Task<ClassBatchResponseDto> UpdateBatchStatusAsync(string batchcode, ClassBatchStatusUpdateDto dto)
        {
            var batch = await batchrepo.GetByCodeAsync(batchcode);

            if (batch == null)
            {
                return new ClassBatchResponseDto
                {
                    success = false,
                    message = "Batch not found"
                };
            }

            batch.IsActive = dto.IsActive;

            await batchrepo.UpdateAsync(batch);

            return new ClassBatchResponseDto
            {
                success = true,
                message = dto.IsActive
                    ? "Batch activated successfully"
                    : "Batch deactivated successfully",
                batch_details = MapBatch(batch)
            };
        }

        // SOFT DELETE BATCH
        public async Task<ClassBatchResponseDto> DeleteBatchAsync(string batchcode)
        {
            var batch = await batchrepo.GetByCodeAsync(batchcode);

            if (batch == null)
            {
                return new ClassBatchResponseDto
                {
                    success = false,
                    message = "Batch not found"
                };
            }

            batch.IsActive = false;

            await batchrepo.UpdateAsync(batch);

            return new ClassBatchResponseDto
            {
                success = true,
                message = "Batch deactivated successfully",
                batch_details = MapBatch(batch)
            };
        }

        // DTO MAPPING
        private static ClassBatchDto MapBatch(ClassBatch batch)
        {
            return new ClassBatchDto
            {
                Id = batch.Id,
                BatchCode = batch.BatchCode,
                ClassName = batch.ClassName,
                BatchName = batch.BatchName,
                AcademicYear = batch.AcademicYear,
                StaffId = batch.StaffId,
                StaffCode = batch.Staff?.StaffCode,
                StaffName = batch.Staff?.FullName,
                Capacity = batch.Capacity,
                IsActive = batch.IsActive,
                CreatedAt = batch.CreatedAt
            };
        }
    }
}