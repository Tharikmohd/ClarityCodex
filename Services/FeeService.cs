using Claritycodex.DTOs.Auth;
using Claritycodex.DTOs.Fee;
using Claritycodex.Interfaces.Repositories;
using Claritycodex.Interfaces.Services;
using Claritycodex.Migrations;
using Claritycodex.Models;

namespace Claritycodex.Services
{
    public class FeeService : IFeeService
    {
        private readonly IFeeRepository feerepo;
        public FeeService(IFeeRepository frepo)
        {
            feerepo = frepo;
        }
        public async Task<AuthResponseDto> CreateAsync(FeeCreateDto dto)
        {
            var student = await feerepo.GetStudentByCodeAsync(dto.StudentCode);
            if(student == null)
            {
                return new AuthResponseDto
                {
                    success = false,
                    message = "No Student Found"
                };
            }

            var fees = new Fee
            {
                StudentId = student.Id,
                FeeTitle = dto.FeeTitle,
                Amount = dto.Amount,
                DueDate = dto.DueDate
            };
            
            await feerepo.AddAsync(fees);
            return new AuthResponseDto
            {
                success = true,
                message = "Fee Details saved successfully"
            };
        }

        public async Task<AuthResponseDto> DeleteFeeAsync(int id)
        {
            bool result = await feerepo.DeleteAsync(id);

            return new AuthResponseDto
            {
                success = result,
                message = result
                    ? "Fee deleted successfully."
                    : "No Fee Details Found for this ID."
            };
        }

        public async Task<List<FeeDto>> GetAllAsync()
        {
            var fee = await feerepo.GetAllAsync();

            return fee.Select(f => new FeeDto
            {
                Id = f.Id,
                StudentCode = f.Student.StudentCode,
                StudentName = f.Student.Name,
                FeeTitle = f.FeeTitle,
                Amount = f.Amount,
                CreatedAt = f.CreatedAt,
                DueDate = f.DueDate

            }).ToList();
        }

        public async Task<FeeDto?> GetFeeByIdAsync(int id)
        {
            var fee = await feerepo.GetByIdAsync(id);
            if (fee == null)
                return null;

            return new FeeDto
            {
                Id = fee.Id,
                StudentCode = fee.Student.StudentCode,
                StudentName = fee.Student.Name,
                FeeTitle = fee.FeeTitle,
                Amount = fee.Amount,
                CreatedAt = fee.CreatedAt,
                DueDate = fee.DueDate
            };
        }

        public async Task<List<FeeDto>> GetFeeByParentByStdCodeAsync(int userid, string studentcode)
        {
            var islinked = await feerepo.IsStudentLinkedToParentAsync(userid, studentcode);

            if (!islinked)
                return null;

            var fees = await feerepo.GetFeeByStudentCodeAsync(studentcode);
            if (fees.Count == 0)
                return null;

            return fees.Select(f => new FeeDto
            {
                Id = f.Id,
                StudentCode = f.Student.StudentCode,
                StudentName = f.Student.Name,
                FeeTitle = f.FeeTitle,
                Amount = f.Amount,
                CreatedAt = f.CreatedAt,
                DueDate = f.DueDate

            }).ToList();

        }

        public async Task<List<FeeDto>> GetFeeByParentUserIdAsync(int userid)
        {
            var parent = await feerepo.GetFeesByParentUserIdAsync(userid);

            return parent.Select(f => new FeeDto
            {
                Id = f.Id,
                StudentCode = f.Student.StudentCode,
                StudentName = f.Student.Name,
                FeeTitle = f.FeeTitle,
                Amount = f.Amount,
                CreatedAt = f.CreatedAt,
                DueDate = f.DueDate
            }).ToList();
        }

        public async Task<List<FeeDto>> GetFeeByStudentcode(string studentcode)
        {
            var fee = await feerepo.GetByStudentCodeAsync(studentcode);

            return fee.Select(f => new FeeDto
            {
                Id = f.Id,
                StudentCode = f.Student.StudentCode,
                StudentName = f.Student.Name,
                FeeTitle = f.FeeTitle,
                Amount = f.Amount,
                CreatedAt = f.CreatedAt,
                DueDate = f.DueDate

            }).ToList();
        }
        

        public async Task<AuthResponseDto> UpdateFeeAsync(int id, FeeCreateDto dto)
        {
            var fee = await feerepo.GetByIdAsync(id);
            if(fee == null)
            {
                return new AuthResponseDto
                {
                    success = false,
                    message = "No Fee Detail found"
                };
            }
            var student = await feerepo.GetStudentByCodeAsync(dto.StudentCode);

            if (student == null)
            {
                return new AuthResponseDto
                {
                    success = false,
                    message = "No Student Found"
                };
            }

            fee.StudentId = student.Id;
            fee.FeeTitle = dto.FeeTitle;
            fee.Amount = dto.Amount;
            fee.DueDate = dto.DueDate;
            if (dto.Amount <= 0)
            {
                return new AuthResponseDto
                {
                    success = false,
                    message = "Fee amount must be greater than zero"
                };
            }

            bool result = await feerepo.UpdateAsync(fee);

            return new AuthResponseDto
            {
                success = result,
                message = result
                    ? "Fee Details updated successfully"
                    : "Failed to update Fee Details"
            };
        }
    }
}
