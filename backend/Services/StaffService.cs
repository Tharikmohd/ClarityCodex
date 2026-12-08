using Claritycodex.DTOs.Staff;
using Claritycodex.Interfaces.Repositories;
using Claritycodex.Interfaces.Services;
using Claritycodex.Models;
using Microsoft.AspNetCore.Identity;

namespace Claritycodex.Services
{
    public class StaffService : IStaffService
    {
        private readonly IStaffRepository staffrepo;
        private readonly IUserRepository userrepo;
        private readonly IPasswordHasher<User> pwdhasher;

        public StaffService(IStaffRepository srepo,IUserRepository urepo,IPasswordHasher<User> hasher)
        {
            staffrepo = srepo;
            userrepo = urepo;
            pwdhasher = hasher;
        }

        public async Task<StaffResponseDto> RegisterStaffAsync(StaffCreateDto dto)
        {
            if (await userrepo.emailexistsAsync(dto.Email))
            {
                return new StaffResponseDto
                {
                    success = false,
                    message = "Email already registered"
                };
            }

            if (await userrepo.usernameexistsAsync(dto.Username))
            {
                return new StaffResponseDto
                {
                    success = false,
                    message = "Username already registered"
                };
            }

            var user = new User
            {
                Username = dto.Username,
                Fullname = dto.Fullname,
                Email = dto.Email,
                CreatedAt = DateTime.Now,
                role = "staff"
            };

            user.Password = pwdhasher.HashPassword(user, dto.Password);

            await userrepo.AddAsync(user);

            var staff = new Staff
            {
                UserId = user.Id,
                StaffCode = "TMP-" + Guid.NewGuid().ToString("N")[..6],
                FullName = dto.Fullname,
                MobileNo = dto.MobileNo,
                Address = dto.Address,
                Qualification = dto.Qualification,
                Specialization = dto.Specialization,
                JoiningDate = dto.JoiningDate
            };

            await staffrepo.AddAsync(staff);

            staff.StaffCode = "STF-" + staff.Id.ToString("D3");

            await staffrepo.UpdateAsync(staff);

            return new StaffResponseDto
            {
                success = true,
                message = "Staff registration completed successfully",
                user_id = user.Id,
                email = user.Email,
                staff_code = staff.StaffCode,
                role = user.role,
                name = user.Fullname
            };
        }

        public async Task<StaffResponseDto> GetAllStaffAsync()
        {
            var staffs = await staffrepo.GetAllAsync();

            if (staffs == null || !staffs.Any())
            {
                return new StaffResponseDto
                {
                    success = false,
                    message = "No staff members found"
                };
            }

            return new StaffResponseDto
            {
                success = true,
                message = "Staff details retrieved successfully",

                staffs = staffs.Select(s => new StaffDto
                {
                    Id = s.Id,
                    UserId = s.UserId,
                    StaffCode = s.StaffCode,
                    Username = s.User.Username,
                    FullName = s.FullName,
                    Email = s.User.Email,
                    MobileNo = s.MobileNo,
                    Address = s.Address,
                    Qualification = s.Qualification,
                    Specialization = s.Specialization,
                    JoiningDate = s.JoiningDate,
                    IsActive = s.IsActive
                }).ToList()
            };
        }

        public async Task<StaffResponseDto> GetStaffByCodeAsync(string staffcode)
        {
            var staff = await staffrepo.GetByStaffCodeAsync(staffcode);

            if (staff == null)
            {
                return new StaffResponseDto
                {
                    success = false,
                    message = "Staff not found"
                };
            }

            return new StaffResponseDto
            {
                success = true,
                message = "Staff details retrieved successfully",

                staff_details = new StaffDto
                {
                    Id = staff.Id,
                    UserId = staff.UserId,
                    StaffCode = staff.StaffCode,
                    Username = staff.User.Username,
                    FullName = staff.FullName,
                    Email = staff.User.Email,
                    MobileNo = staff.MobileNo,
                    Address = staff.Address,
                    Qualification = staff.Qualification,
                    Specialization = staff.Specialization,
                    JoiningDate = staff.JoiningDate,
                    IsActive = staff.IsActive
                }
            };
        }

        public async Task<StaffResponseDto> UpdateStaffAsync(string staffcode, StaffUpdateDto dto)
        {
            var staff = await staffrepo.GetByStaffCodeAsync(staffcode);

            if (staff == null)
            {
                return new StaffResponseDto
                {
                    success = false,
                    message = "Staff not found"
                };
            }

            staff.FullName = dto.FullName;
            staff.MobileNo = dto.MobileNo;
            staff.Address = dto.Address;
            staff.Qualification = dto.Qualification;
            staff.Specialization = dto.Specialization;
            staff.JoiningDate = dto.JoiningDate;

            await staffrepo.UpdateAsync(staff);

            return new StaffResponseDto
            {
                success = true,
                message = "Staff details updated successfully",
                staff_code = staff.StaffCode,
                name = staff.FullName
            };
        }

        public async Task<StaffResponseDto> UpdateStaffStatusAsync(string staffcode, StaffStatusUpdateDto dto)
        {
            var staff = await staffrepo.GetByStaffCodeAsync(staffcode);

            if (staff == null)
            {
                return new StaffResponseDto
                {
                    success = false,
                    message = "Staff not found"
                };
            }

            staff.IsActive = dto.IsActive;
            staff.User.IsActive = dto.IsActive;

            await staffrepo.UpdateAsync(staff);

            return new StaffResponseDto
            {
                success = true,
                message = dto.IsActive
                    ? "Staff activated successfully"
                    : "Staff deactivated successfully",
                staff_code = staff.StaffCode,
                name = staff.FullName
            };
        }

        public async Task<StaffResponseDto> DeleteStaffAsync(string staffcode)
        {
            var staff = await staffrepo.GetByStaffCodeAsync(staffcode);

            if (staff == null)
            {
                return new StaffResponseDto
                {
                    success = false,
                    message = "Staff not found"
                };
            }

            staff.User.IsActive = false;
            staff.IsActive = false;

            await staffrepo.UpdateAsync(staff);

            return new StaffResponseDto
            {
                success = true,
                message = "Staff account deactivated successfully",
                staff_code = staff.StaffCode,
                name = staff.FullName
            };
        }
    }
}