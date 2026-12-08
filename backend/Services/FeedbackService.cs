using Claritycodex.DTOs.Auth;
using Claritycodex.DTOs.Feedback;
using Claritycodex.Enums;
using Claritycodex.Interfaces.Repositories;
using Claritycodex.Interfaces.Services;
using Claritycodex.Models;

namespace Claritycodex.Services
{
    public class FeedbackService : IFeedbackService
    {
        private readonly IFeedbackRepository feedrepo;
        private readonly IParentRepository parentrepo;
        private readonly IStudentRepository studentrepo;
        private readonly IParentStudentRepository parentstudentrepo;

        public FeedbackService(IFeedbackRepository repo, IParentRepository prepo, IParentStudentRepository psrepo, IStudentRepository stdrepo)
        {
            feedrepo = repo;
            parentrepo = prepo;
            studentrepo = stdrepo;
            parentstudentrepo = psrepo;
        }
        public async Task<AuthResponseDto> CreateFeedbackAsync(int userid, FeedbackCreateDto dto)
        {
            var parent = await parentrepo.GetUserIdAsync(userid);
            if (parent == null)
            {
                return new AuthResponseDto
                {
                    success = false,
                    message = "Parent not found on this Id"
                };
            }
            if (string.IsNullOrWhiteSpace(dto.Message))
            {
                return new AuthResponseDto
                {
                    success = false,
                    message = "Feedback message is required"
                };
            }

            Student? student = null;

            if (!string.IsNullOrWhiteSpace(dto.StudentCode))
            {
                student = await studentrepo.GetByStudentcodeAsync(dto.StudentCode);

                if (student == null)
                {
                    return new AuthResponseDto
                    {
                        success = false,
                        message = "Student not found"
                    };
                }
                var islinked = await parentstudentrepo.IsAlreadyLinkedAsync(parent.Id,student.Id);

            if (!islinked)
            {
                return new AuthResponseDto
                {
                    success = false,
                    message = "This student is not linked to your parent account"
                };
            }
        }

        var feed = new Feedback
        {
            ParentId = parent.Id,
            StudentId = student?.Id,
            Message = dto.Message.Trim(),
            Status = FeedbackStatus.Pending,
            CreatedAt = DateTime.Now
        };
            await feedrepo.AddAsync(feed);
            return new AuthResponseDto
            {
                success = true,
                message = "Feedback created Successfully"
            };
        }

        public async Task<AuthResponseDto> DeleteMyFeedbackAsync(int userid, int id)
        {
            var feed = await feedrepo.GetByIdAsync(id);

            if (feed == null)
            {
                return new AuthResponseDto
                {
                    success = false,
                    message = "Feedback not found"
                };
            }

            if (feed.Parent.UserId != userid)
            {
                return new AuthResponseDto
                {
                    success = false,
                    message = "You are not authorized to delete this feedback"
                };
            }

            if (feed.Status != FeedbackStatus.Pending)
            {
                return new AuthResponseDto
                {
                    success = false,
                    message = "Only pending feedback can be deleted"
                };
            }

            await feedrepo.DeleteAsync(feed);

            return new AuthResponseDto
            {
                success = true,
                message = "Feedback deleted successfully"
            };
        }

        public async Task<AuthResponseDto> EditFeedbackAsync(int userid, int id, FeedbackEditDto dto)
        {
            var feed = await feedrepo.GetByIdAsync(id);

            if (feed == null)
            {
                return new AuthResponseDto
                {
                    success = false,
                    message = "Feedback not found"
                };
            }

            if (feed.Parent.UserId != userid)
            {
                return new AuthResponseDto
                {
                    success = false,
                    message = "You are not authorized to edit this feedback"
                };
            }

            if (feed.Status != FeedbackStatus.Pending)
            {
                return new AuthResponseDto
                {
                    success = false,
                    message = "Feedback has already been read and cannot be edited"
                };
            }

            if (string.IsNullOrWhiteSpace(dto.Message))
            {
                return new AuthResponseDto
                {
                    success = false,
                    message = "Feedback message cannot be empty"
                };
            }

            feed.Message = dto.Message.Trim();
            await feedrepo.UpdateAsync(feed);

            return new AuthResponseDto
            {
                success = true,
                message = "Feedback has been updated with new message"
            };
        }

        public async Task<List<FeedbackDto>> GetAllFeedbackAsync()
        {
            var result = await feedrepo.GetAllAsync();

            return result.Select(f => new FeedbackDto
            {
                Id = f.Id,
                StudentCode = f.Student?.StudentCode,
                StudentName = f.Student?.Name,
                ParentName = f.Parent.FullName,
                Message = f.Message,
                CreatedAt = f.CreatedAt,
                Status = f.Status,
                AdminReply = f.AdminReply,
                RepliedAt = f.RepliedAt

            }).ToList();
        }

        public async Task<FeedbackDto?> GetFeedbackByIdAsync(int id)
        {
            var feed = await feedrepo.GetByIdAsync(id);
            if (feed == null)
                return null;

            return new FeedbackDto
            {
                Id = feed.Id,
                StudentCode = feed.Student?.StudentCode,
                StudentName = feed.Student?.Name,
                ParentName = feed.Parent.FullName,
                Message = feed.Message,
                Status = feed.Status,
                CreatedAt = feed.CreatedAt,
                AdminReply = feed.AdminReply,
                RepliedAt = feed.RepliedAt
            };
        }

        public async Task<List<FeedbackDto>> GetMyFeedbackAsync(int userid)
        {
            var feed = await feedrepo.GetByParentIdAsync(userid);

            return feed.Select(a => new FeedbackDto
            {
                Id = a.Id,
                StudentCode = a.Student?.StudentCode,
                StudentName = a.Student?.Name,
                ParentName = a.Parent.FullName,
                Message = a.Message,
                Status = a.Status,
                CreatedAt = a.CreatedAt,
                AdminReply = a.AdminReply,
                RepliedAt = a.RepliedAt
            }).ToList();
        }

        public async Task<FeedbackDto?> GetMyFeedbackByIdAsync(int userid, int id)
        {
            var feed = await feedrepo.GetByIdAsync(id);

            if (feed == null || feed.Parent.UserId != userid)
                return null;

            return new FeedbackDto
            {
                Id = feed.Id,
                ParentName = feed.Parent.FullName,
                StudentCode = feed.Student?.StudentCode,
                StudentName = feed.Student?.Name,
                Message = feed.Message,
                Status = feed.Status,
                AdminReply = feed.AdminReply,
                CreatedAt = feed.CreatedAt,
                RepliedAt = feed.RepliedAt
            };
        }

        public async Task<AuthResponseDto> UpdateFeedbackAsync(int id, FeedbackUpdateDto dto)
        {
            var feed = await feedrepo.GetByIdAsync(id);
            if(feed == null)
            {
                return new AuthResponseDto
                {
                    success = false,
                    message = "No Feedback found on this Id"
                };
            }

            if (dto.Status == FeedbackStatus.Replied)
            {
                if (string.IsNullOrWhiteSpace(dto.AdminReply))
                {
                    return new AuthResponseDto
                    {
                        success = false,
                        message = "Admin reply is required when status is Replied"
                    };
                }

                
            }
            if (dto.Status == FeedbackStatus.Replied)
            {
                feed.RepliedAt = DateTime.Now;
            }

            feed.Status = dto.Status;
            if (dto.AdminReply != null)
            {
                feed.AdminReply = dto.AdminReply.Trim();
            }

            await feedrepo.UpdateAsync(feed);
            return new AuthResponseDto
            {
                success = true,
                message = "Feedback status updated successfully"
            };
        }
    }
}
