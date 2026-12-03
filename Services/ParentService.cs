using Claritycodex.DTOs.Parent;
using Claritycodex.DTOs.ParentStudent;
using Claritycodex.Interfaces.Repositories;
using Claritycodex.Interfaces.Services;
using Claritycodex.Models;
using Microsoft.AspNetCore.Identity;

namespace Claritycodex.Services
{
    public class ParentService : IParentService
    {
        private readonly IParentRepository parentrepo;
        private readonly IPasswordHasher<User> pwdhasher;
        private readonly IUserRepository userrepo;
        public ParentService(IParentRepository prepo, IPasswordHasher<User> hasher, IUserRepository usrepo)
        {
            parentrepo = prepo;
            pwdhasher = hasher;
            userrepo = usrepo;
        }

        public async Task<ParentResponseDto> DeleteParentAsync(string parentcode)
        {
            var deleted = await parentrepo.DeleteParentAsync(parentcode);

            if(!deleted)
            {
                return new ParentResponseDto
                {
                    success = false,
                    message = "Parent not found"
                };
            }

            return new ParentResponseDto
            {
                success = true,
                message = "Parent deleted successfully",
                parent_code = parentcode
            };

        }

        public async Task<ParentResponseDto> GetParentAsync()
        {
            var parents = await parentrepo.GetParentAsync();

            if (parents == null || !parents.Any())
            {
                return new ParentResponseDto
                {
                    success = false,
                    message = "No parents found"
                };
            }

            return new ParentResponseDto
            {
                success = true,
                message = "Parents retrieved successfully",

                parents = parents.Select(p => new ParentDto
                {
                    Id = p.Id,
                    ParentCode = p.ParentCode,
                    FullName = p.FullName,
                    Mobileno = p.Mobileno,
                    Address = p.Address,
                    UserId = p.UserId,
                    IsActive = p.IsActive,

                    Students = p.ParentStudents.Select(ps => new ParentStudentDto
                    {
                        Id = ps.Student.Id,
                        StudentCode = ps.Student.StudentCode,
                        FullName = ps.Student.Name,
                        Class = ps.Student.Class
                        
                    }).ToList()

                }).ToList()
            };
        }

        public async Task<ParentResponseDto> RegisterParentAsync(ParentRegistrationDto dto)
        {
            if (await userrepo.emailexistsAsync(dto.Email))
            {
                return new ParentResponseDto
                {
                    success = false,
                    message = "Email already registered"
                };
            }

            if (await userrepo.usernameexistsAsync(dto.Username))
            {
                return new ParentResponseDto
                {
                    success = false,
                    message = "Username already registered"
                };
            }

            var user = new User
            {
                Username = dto.Username,
                Email = dto.Email,
                Fullname = dto.Fullname,
                CreatedAt = DateTime.Now,
                role = "Parent"
                
            };

            user.Password = pwdhasher.HashPassword(user, dto.Password);

            await userrepo.AddAsync(user);


            var parent = new Parent
            {
                FullName = dto.Fullname,
                ParentCode = "TMP-" + Guid.NewGuid().ToString("N")[..6],
                Address = dto.Address,
                UserId = user.Id,
                Mobileno = dto.Mobileno
            };

            await parentrepo.AddAsync(parent);

            parent.ParentCode = "Prt-" + parent.Id.ToString("D3");

            await parentrepo.UpdateAsync(parent);

            return new ParentResponseDto
            {
                success = true,
                message = "Parent Registration done successfully",
                user_id = user.Id,
                email = user.Email,
                parent_code = parent.ParentCode,
                role = user.role,
                name = user.Fullname
            };


        }

        public async Task<ParentResponseDto> UpdateParentAsync(string parentcode, ParentUpdateDto dto)
        {
            var parent = await parentrepo.GetbyParentcodeAsync(parentcode);

            if(parent == null)
            {
                return new ParentResponseDto
                {
                    success = false,
                    message = "Parent not found"
                };
            }

            parent.FullName = dto.FullName;
            parent.Mobileno = dto.Mobileno;
            parent.Address = dto.Address;

            await parentrepo.UpdateAsync(parent);

            return new ParentResponseDto
            {
                success = true,
                message = "Parent details updated successfully",
                parent_code = parent.ParentCode,
                name = parent.FullName
            };
        }

        public async Task<ParentResponseDto> UpdateParentStatusAsync(string parentcode,ParentStatusUpdateDto dto)
        {
            var parent = await parentrepo.GetParentWithUserAsync(parentcode);

            if (parent == null)
            {
                return new ParentResponseDto
                {
                    success = false,
                    message = "Parent not found"
                };
            }

            parent.IsActive = dto.IsActive;
            parent.User.IsActive = dto.IsActive;

            await parentrepo.UpdateAsync(parent);

            return new ParentResponseDto
            {
                success = true,
                message = dto.IsActive
                    ? "Parent activated successfully"
                    : "Parent deactivated successfully", 
                parent_code = parent.ParentCode,
                name = parent.FullName
            };
        }
    }
}
