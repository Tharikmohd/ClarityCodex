using Claritycodex.DTOs.LeaveRequest;
using Claritycodex.Interfaces.Repositories;
using Claritycodex.Interfaces.Services;
using Claritycodex.Enums;
using Claritycodex.Models;

namespace Claritycodex.Services
{
    public class LeaveRequestService : ILeaveRequestService
    {
        private readonly ILeaveRequestRepository leaverepo;
        public LeaveRequestService(ILeaveRequestRepository leaveresquest)
        {
            leaverepo = leaveresquest;
        }

        public async Task<LeaveRequestResponseDto> CancelLeaveRequestAsync(int userid, int id)
        {
            var getleave = await leaverepo.GetByParentUserIdAndLeaveIdAsync(userid, id);
            if(getleave == null)
            {
                return new LeaveRequestResponseDto
                {
                    success = false,
                    message = "No Leave Request found"
                };
            }
            if(getleave.Status != LeaveRequestStatus.Pending)
            {
                return new LeaveRequestResponseDto
                {
                    success = false,
                    message = "Only Pending requests can be cancelled"
                };
            }
            getleave.Status = LeaveRequestStatus.Cancelled;
            await leaverepo.UpdateAsync(getleave);
            return new LeaveRequestResponseDto
            {
                success = true,
                message = "Your Leave Reuest has been cancelled"
            };


        }

        public async Task<LeaveRequestResponseDto> CreateLeaveRequestAsync(int userid, LeaveRequestCreateDto dto)
        {
            var std = await leaverepo.GetStudentByCodeAsync(dto.StudentCode);
            if(std == null)
            {
                return new LeaveRequestResponseDto
                {
                    success = false,
                    message = "Student not found"
                };
            }
            var parent = await leaverepo.IsStudentLinkedToParentAsync(userid, std.Id);
            if(!parent)
            {
                return new LeaveRequestResponseDto
                {
                    success = false,
                    message = "Student and Parent are not linked"
                };
            }
            if(dto.FromDate > dto.ToDate)
            {
                return new LeaveRequestResponseDto
                {
                    success = false,
                    message = "From Date can't be greater than To Date"
                };
            }
            if (dto.FromDate < DateOnly.FromDateTime(DateTime.Today))
            {
                return new LeaveRequestResponseDto
                {
                    success = false,
                    message = "Leave date cannot be in the past"
                };
            }

            if (string.IsNullOrWhiteSpace(dto.Reason))
            {
                return new LeaveRequestResponseDto
                {
                    success = false,
                    message = "Leave reason is required"
                };
            }

            var request = new LeaveRequest
            {
                StudentId = std.Id,
                FromDate = dto.FromDate,
                ToDate = dto.ToDate,
                Reason = dto.Reason,
                RequestDate = DateTime.Now,
                Status = LeaveRequestStatus.Pending
            };

            await leaverepo.AddAsync(request);
            


            return new LeaveRequestResponseDto
            {
                success = true,
                message = "Leave Request Created Successfully"
            };


        }

        public async Task<List<LeaveRequestDto>> GetAllLeaveRequestsAsync()
        {
            var leave = await leaverepo.GetAllAsync();
            return leave.Select(a => new LeaveRequestDto
            {
                Id = a.Id,
                StudentCode = a.Student.StudentCode,
                StudentName = a.Student.Name,
                FromDate = a.FromDate,
                ToDate = a.ToDate,
                Reason = a.Reason,
                RequestDate = a.RequestDate,
                ReviewRemarks = a.ReviewRemarks,
                Status = a.Status
            }).ToList();

        }

        public async Task<List<LeaveRequestDto>> GetMyLeaveRequestsAsync(int userid)
        {
            var getid = await leaverepo.GetByParentUserIdAsync(userid);

            return getid.Select(a => new LeaveRequestDto
            {
                Id = a.Id,
                StudentCode = a.Student.StudentCode,
                StudentName = a.Student.Name,
                FromDate = a.FromDate,
                ToDate = a.ToDate,
                Reason = a.Reason,
                RequestDate = a.RequestDate,
                ReviewRemarks = a.ReviewRemarks,
                Status = a.Status
            }).ToList();
        }

        public async Task<LeaveRequestResponseDto> ReviewLeaveRequestAsync(int id, LeaveRequestReviewDto dto)
        {
            var request = await leaverepo.GetByIdAsync(id);

            if(request == null)
            {
                return new LeaveRequestResponseDto
                {
                    success = false,
                    message = "No Leave Request in Queue"
                };

            }
            if(dto.Status != LeaveRequestStatus.Approved && 
                dto.Status != LeaveRequestStatus.Rejected)
            {
                return new LeaveRequestResponseDto
                {
                    success = false,
                    message = "Only Approved & Rejected status is allowed"
                };
            }

            if (request.Status != LeaveRequestStatus.Pending)
            {
                return new LeaveRequestResponseDto
                {
                    success = false,
                    message = "This leave request has already been reviewed"
                };
            }        
                 request.Status = dto.Status;
                 request.ReviewRemarks = dto.ReviewRemarks;

                await leaverepo.UpdateAsync(request);

            return new LeaveRequestResponseDto
            {
                success = true,
                message = "Leave Review has done"
            };



        }
    }
}
