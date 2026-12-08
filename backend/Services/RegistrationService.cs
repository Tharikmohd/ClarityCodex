
using System.Security.Cryptography;
using Claritycodex.Data;
using Claritycodex.DTOs.Auth;
using Claritycodex.DTOs.Registration;
using Claritycodex.Interfaces.Repositories;
using Claritycodex.Interfaces.Services;
using Claritycodex.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Claritycodex.Services
{
    public class RegistrationService : IRegistrationService
    {
        private readonly IRegistrationRequestRepository requestRepo;
        private readonly IUserRepository userRepo;
        private readonly IPasswordHasher<User> userHasher;
        private readonly IPasswordHasher<RegistrationRequest> otpHasher;
        private readonly IEmailService emailService;
        private readonly AppDbContext dbcontext;
        private readonly ILogger<RegistrationService> logger;

        public RegistrationService(
            IRegistrationRequestRepository registrationRepository,
            IUserRepository userRepository,
            IPasswordHasher<User> passwordHasher,
            IPasswordHasher<RegistrationRequest> registrationOtpHasher,
            IEmailService email,
            AppDbContext context,
            ILogger<RegistrationService> log)
        {
            requestRepo = registrationRepository;
            userRepo = userRepository;
            userHasher = passwordHasher;
            otpHasher = registrationOtpHasher;
            emailService = email;
            dbcontext = context;
            logger = log;
        }

        public async Task<AuthResponseDto> SubmitRequestAsync(
            RegistrationRequestDto dto)
        {
            var username = dto.Username.Trim();
            var email = dto.Email.Trim().ToLowerInvariant();
            var fullname = dto.Fullname.Trim();
            var requestedRole = dto.RequestedRole.Trim().ToLowerInvariant();

            if (requestedRole != "admin" && requestedRole != "staff")
            {
                return Failure("Invalid requested role.");
            }

            if (await userRepo.usernameexistsAsync(username) ||
                await userRepo.emailexistsAsync(email))
            {
                return Failure("Username or email is already registered.");
            }

            var emailRequest = await requestRepo.GetByEmailAsync(email);
            var usernameRequest = await requestRepo.GetByUsernameAsync(username);

            if (emailRequest != null &&
                usernameRequest != null &&
                emailRequest.Id != usernameRequest.Id)
            {
                return Failure("Username or email already has a registration request.");
            }

            var request = emailRequest ?? usernameRequest;

            if (request != null)
            {
                if (request.IsApproved)
                {
                    return Failure("This registration has already been approved.");
                }

                if (!request.IsRejected &&
                    !request.IsOtpUsed &&
                    request.OtpExpiresAt > DateTime.UtcNow &&
                    DateTime.UtcNow < request.OtpCreatedAt.AddSeconds(60))
                {
                    return Failure("Please wait 60 seconds before requesting another OTP.");
                }
            }
            else
            {
                request = new RegistrationRequest();
            }

            var adminEmail = Environment.GetEnvironmentVariable(
                "ADMIN_APPROVAL_EMAIL");

            if (string.IsNullOrWhiteSpace(adminEmail))
            {
                logger.LogError("ADMIN_APPROVAL_EMAIL is not configured.");
                return Failure("Registration approval is temporarily unavailable.");
            }

            // Hash the applicant's password using the User password hasher.
            var userForHash = new User
            {
                Username = username,
                Fullname = fullname,
                Email = email
            };

            request.Username = username;
            request.Fullname = fullname;
            request.Email = email;
            request.PasswordHash = userHasher.HashPassword(
                userForHash, dto.Password);
            request.RequestedRole = requestedRole;

            // Generate a secure six-digit OTP.
            var otp = RandomNumberGenerator.GetInt32(100000, 1000000)
                .ToString();

            request.OtpHash = otpHasher.HashPassword(request, otp);
            request.CreatedAt = DateTime.UtcNow;
            request.OtpCreatedAt = DateTime.UtcNow;
            request.OtpExpiresAt = DateTime.UtcNow.AddMinutes(5);
            request.IsApproved = false;
            request.IsRejected = false;
            request.IsOtpUsed = false;
            request.FailedAttempts = 0;

            // Reset previous approval/rejection audit information.
            request.ApprovedRole = null;
            request.ApprovedByUserId = null;
            request.ApprovedAt = null;

            request.RejectedByUserId = null;
            request.RejectedAt = null;
            request.RejectionReason = null;

            try
            {
                if (request.Id == 0)
                {
                    await requestRepo.AddAsync(request);
                }
                else
                {
                    await requestRepo.UpdateAsync(request);
                }

                await emailService.SendEmailAsync(
                    adminEmail,
                    "Claritycodex - Registration Approval Request",
                    $@"
                    <h2>Claritycodex Registration Approval</h2>
                    <p>A new registration request has been submitted.</p>
                    <p><b>Name:</b> {System.Net.WebUtility.HtmlEncode(fullname)}</p>
                    <p><b>Email:</b> {System.Net.WebUtility.HtmlEncode(email)}</p>
                    <p><b>Username:</b> {System.Net.WebUtility.HtmlEncode(username)}</p>
                    <p><b>Requested Role:</b> {System.Net.WebUtility.HtmlEncode(requestedRole)}</p>
                    <h1>{otp}</h1>
                    <p>This OTP expires in 5 minutes.</p>
                    <p>Do not share this OTP with anyone.</p>"
                );
            }
            catch (Exception ex)
            {
                request.IsOtpUsed = true;

                try
                {
                    await requestRepo.UpdateAsync(request);
                }
                catch (Exception updateException)
                {
                    logger.LogError(
                        updateException,
                        "Unable to invalidate registration OTP for RequestId {RequestId}",
                        request.Id);
                }

                logger.LogError(
                    ex,
                    "Registration request email failed for RequestId {RequestId}",
                    request.Id);

                return Failure("Unable to send approval email. Please try again later.");
            }

            return new AuthResponseDto
            {
                success = true,
                message = "Registration request submitted. Approval is pending."
            };
        }

        public async Task<List<PendingRegistrationDto>> GetPendingRequestsAsync()
        {
            var requests = await requestRepo.GetPendingRequestsAsync();

            return requests
                        .Where(x => !x.IsApproved && !x.IsRejected)
                .Select(x => new PendingRegistrationDto
                {
                    Id = x.Id,
                    Username = x.Username,
                    Fullname = x.Fullname,
                    Email = x.Email,
                    RequestedRole = x.RequestedRole,
                    CreatedAt = x.CreatedAt
                })
                .ToList();
        }


        public async Task<AuthResponseDto> ApproveRequestAsync(int adminUserId,ApproveRegistrationDto dto)
        {
            // Only an active administrator can approve registrations.
            var admin = await userRepo.GetByIdAsync(adminUserId);

            if (admin == null ||
                !admin.IsActive ||
                !string.Equals(
                    admin.role,
                    "admin",
                    StringComparison.OrdinalIgnoreCase))
            {
                return Failure("Only an active administrator can approve registrations.");
            }

            var approvedRole = dto.ApprovedRole.Trim().ToLowerInvariant();

            if (approvedRole != "admin" && approvedRole != "staff")
            {
                return Failure("Invalid approval role.");
            }

            var request = await requestRepo.GetByIdAsync(dto.RequestId);

            if (request == null ||
                request.IsApproved ||
                request.IsRejected ||
                request.IsOtpUsed)
            {
                return Failure("Invalid or already processed registration request.");
            }

            // Check OTP expiry.
            if (request.OtpExpiresAt <= DateTime.UtcNow)
            {
                request.IsOtpUsed = true;
                await requestRepo.UpdateAsync(request);

                return Failure("OTP has expired. Ask the applicant to submit the request again.");
            }

            if (request.FailedAttempts >= 5)
            {
                return Failure("OTP verification limit exceeded.");
            }

            // Verify OTP.
            var otpResult = otpHasher.VerifyHashedPassword(
                request,
                request.OtpHash,
                dto.Otp);

            if (otpResult == PasswordVerificationResult.Failed)
            {
                request.FailedAttempts++;

                if (request.FailedAttempts >= 5)
                {
                    request.IsOtpUsed = true;
                }

                await requestRepo.UpdateAsync(request);

                return Failure(
                    request.FailedAttempts >= 5
                        ? "OTP verification limit exceeded."
                        : "Invalid OTP.");
            }

            // Recheck existing accounts before creating the user.
            if (await userRepo.usernameexistsAsync(request.Username) ||
                await userRepo.emailexistsAsync(request.Email))
            {
                request.IsOtpUsed = true;
                request.IsRejected = true;

                request.RejectedByUserId = adminUserId;
                request.RejectedAt = DateTime.UtcNow;
                request.RejectionReason = "Username or email is already registered.";

                await requestRepo.UpdateAsync(request);

                return Failure("Username or email is already registered.");
            }

            await using var transaction =
                await dbcontext.Database.BeginTransactionAsync();

            try
            {
                var newUser = new User
                {
                    Username = request.Username,
                    Fullname = request.Fullname,
                    Email = request.Email,
                    Password = request.PasswordHash,
                    role = approvedRole,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true,
                    TokenVersion = 1,
                    FailedLoginAttempts = 0,
                    WhatsAppOptIn = false
                };

                // Mark request as approved.
                request.IsOtpUsed = true;
                request.IsApproved = true;

                // Approval audit tracking.
                request.ApprovedRole = approvedRole;
                request.ApprovedByUserId = adminUserId;
                request.ApprovedAt = DateTime.UtcNow;

                await userRepo.AddAsync(newUser);
                await requestRepo.UpdateAsync(request);

                await transaction.CommitAsync();

                // Send confirmation email after successful approval.
                try
                {
                    await emailService.SendEmailAsync(
                        request.Email,
                        "Claritycodex - Registration Approved",
                        $@"
                    <h2>Registration Approved</h2>
                    <p>Hello {System.Net.WebUtility.HtmlEncode(request.Fullname)},</p>
                    <p>Your Claritycodex registration has been approved.</p>
                    <p><b>Username:</b> {System.Net.WebUtility.HtmlEncode(request.Username)}</p>
                    <p><b>Approved Role:</b> {System.Net.WebUtility.HtmlEncode(approvedRole)}</p>
                    <p>You can now log in to your account.</p>"
                    );
                }
                catch (Exception emailEx)
                {
                    logger.LogError(
                        emailEx,
                        "Approval confirmation email failed for RequestId {RequestId}",
                        request.Id);
                }

                return new AuthResponseDto
                {
                    success = true,
                    message = "Registration approved and account created successfully.",
                    user_id = newUser.Id,
                    name = newUser.Fullname,
                    email = newUser.Email,
                    role = newUser.role
                };
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();

                logger.LogError(
                    ex,
                    "Registration approval failed for RequestId {RequestId}",
                    request.Id);

                return Failure("Unable to approve registration. Please try again.");
            }
        }

        public async Task<AuthResponseDto> RejectRequestAsync(int adminUserId,RejectRegistrationDto dto)
        {
            // Verify active administrator.
            var admin = await userRepo.GetByIdAsync(adminUserId);

            if (admin == null ||
                !admin.IsActive ||
                !string.Equals(
                    admin.role,
                    "admin",
                    StringComparison.OrdinalIgnoreCase))
            {
                return Failure("Only an active administrator can reject registrations.");
            }

            // Find registration request.
            var request = await requestRepo.GetByIdAsync(dto.RequestId);

            if (request == null)
            {
                return Failure("Registration request not found.");
            }

            if (request.IsApproved || request.IsRejected)
            {
                return Failure("Registration request is already processed.");
            }

            // Reject registration and invalidate OTP.
            request.IsRejected = true;
            request.IsOtpUsed = true;

            // Rejection audit tracking.
            request.RejectedByUserId = adminUserId;
            request.RejectedAt = DateTime.UtcNow;
            request.RejectionReason = string.IsNullOrWhiteSpace(dto.RejectionReason)
                ? null
                : dto.RejectionReason.Trim();

            await requestRepo.UpdateAsync(request);

            // Send rejection notification to the applicant.
            try
            {
                var rejectionReason = string.IsNullOrWhiteSpace(request.RejectionReason)
                    ? "No specific reason was provided."
                    : System.Net.WebUtility.HtmlEncode(request.RejectionReason);

                await emailService.SendEmailAsync(
                    request.Email,
                    "Claritycodex - Registration Request Update",
                    $@"
                        <h2>Registration Request Update</h2>

                        <p>Hello {System.Net.WebUtility.HtmlEncode(request.Fullname)},</p>

                        <p>Thank you for your interest in Claritycodex.</p>

                        <p>Unfortunately, your registration request has not been approved.</p>

                        <p><b>Username:</b> {System.Net.WebUtility.HtmlEncode(request.Username)}</p>

                        <p><b>Requested Role:</b> {System.Net.WebUtility.HtmlEncode(request.RequestedRole)}</p>

                        <p><b>Reason:</b> {rejectionReason}</p>

                        <p>If you have questions, please contact the Claritycodex administration team.</p>

                        <p>Regards,<br/>
                        Claritycodex Administration Team</p>"
                );
            }
            catch (Exception emailEx)
            {
                logger.LogError(
                    emailEx,
                    "Registration rejection email failed for RequestId {RequestId}",
                    request.Id);
            }

            return new AuthResponseDto
            {
                success = true,
                message = "Registration request rejected successfully."
            };
        }


        private static AuthResponseDto Failure(string message)
        {
            return new AuthResponseDto
            {
                success = false,
                message = message
            };
        }

        public async Task<RegistrationHistoryResponseDto> GetRegistrationHistoryAsync(RegistrationHistoryQueryDto query)
        {
            if (query == null)
            {
                throw new ArgumentNullException(nameof(query));
            }

            if (query.PageNumber < 1 || query.PageSize < 1 || query.PageSize > 100)
            {
                throw new ArgumentException(
                    "Page number must be at least 1 and page size must be between 1 and 100.");
            }

            var requests = await requestRepo.GetRegistrationHistoryAsync();

            // Apply status filter.
            var filteredRequests = query.Status?.Trim().ToLower() switch
            {
                "approved" => requests.Where(x => x.IsApproved).ToList(),
                "rejected" => requests.Where(x => x.IsRejected).ToList(),
                "all" or null or "" => requests,
                _ => throw new ArgumentException(
                    "Invalid status. Use all, approved, or rejected.")
            };

            // Calculate pagination.
            var totalRecords = filteredRequests.Count;

            var totalPages = (int)Math.Ceiling(
                totalRecords / (double)query.PageSize);

            var pagedRequests = filteredRequests
                .Skip((query.PageNumber - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToList();

            // Collect administrator IDs only for the current page.
            var adminIds = pagedRequests
                .SelectMany(x => new int?[]
                {
            x.ApprovedByUserId,
            x.RejectedByUserId
                })
                .Where(x => x.HasValue)
                .Select(x => x!.Value)
                .Distinct()
                .ToList();

            var admins = await dbcontext.user
                .AsNoTracking()
                .Where(x => adminIds.Contains(x.Id))
                .ToDictionaryAsync(x => x.Id, x => x.Fullname);

            var records = pagedRequests.Select(x => new RegistrationHistoryDto
            {
                Id = x.Id,
                Username = x.Username,
                Fullname = x.Fullname,
                Email = x.Email,
                RequestedRole = x.RequestedRole,
                ApprovedRole = x.ApprovedRole,
                IsApproved = x.IsApproved,
                IsRejected = x.IsRejected,

                ApprovedByUserId = x.ApprovedByUserId,
                ApprovedByName = x.ApprovedByUserId.HasValue &&
                                 admins.TryGetValue(x.ApprovedByUserId.Value, out var approvedName)
                    ? approvedName
                    : null,

                ApprovedAt = x.ApprovedAt,

                RejectedByUserId = x.RejectedByUserId,
                RejectedByName = x.RejectedByUserId.HasValue &&
                                 admins.TryGetValue(x.RejectedByUserId.Value, out var rejectedName)
                    ? rejectedName
                    : null,

                RejectedAt = x.RejectedAt,
                RejectionReason = x.RejectionReason,
                CreatedAt = x.CreatedAt
            }).ToList();

            return new RegistrationHistoryResponseDto
            {
                TotalRecords = totalRecords,
                PageNumber = query.PageNumber,
                PageSize = query.PageSize,
                TotalPages = totalPages,
                Records = records
            };
        }

        public async Task<AuthResponseDto> ResendApprovalOtpAsync(int adminUserId,int requestId)
        {

            // Verify active administrator.
            var admin = await userRepo.GetByIdAsync(adminUserId);

            if (admin == null ||
                !admin.IsActive ||
                !string.Equals(
                    admin.role,
                    "admin",
                    StringComparison.OrdinalIgnoreCase))
            {
                return Failure("Only an active administrator can resend approval OTP.");
            }

            // Find registration request.
            var request = await requestRepo.GetByIdAsync(requestId);

            if (request == null ||
                 request.IsApproved ||
                 request.IsRejected)
            {
                return Failure("Invalid or already processed registration request.");
            }

            if (DateTime.UtcNow < request.OtpCreatedAt.AddSeconds(60))
            {
                return Failure("Please wait 60 seconds before resending the approval OTP.");
            }

            var adminEmail = Environment.GetEnvironmentVariable(
                "ADMIN_APPROVAL_EMAIL");

            if (string.IsNullOrWhiteSpace(adminEmail))
            {
                logger.LogError("ADMIN_APPROVAL_EMAIL is not configured.");

                return Failure("Registration approval is temporarily unavailable.");
            }

            // Generate a new secure six-digit OTP.
            var otp = RandomNumberGenerator.GetInt32(100000, 1000000)
                .ToString();

            request.OtpHash = otpHasher.HashPassword(request, otp);
            request.CreatedAt = DateTime.UtcNow;
            request.OtpCreatedAt = DateTime.UtcNow;
            request.OtpExpiresAt = DateTime.UtcNow.AddMinutes(5);
            request.FailedAttempts = 0;
            request.IsOtpUsed = false;

            try
            {
                // Save the new OTP before sending the email.
                await requestRepo.UpdateAsync(request);

                await emailService.SendEmailAsync(
                    adminEmail,
                    "Claritycodex - Registration Approval OTP",
                    $@"
                    <h2>Registration Approval OTP</h2>
                    <p>A new approval OTP has been generated.</p>
                    <p><b>Name:</b> {System.Net.WebUtility.HtmlEncode(request.Fullname)}</p>
                    <p><b>Email:</b> {System.Net.WebUtility.HtmlEncode(request.Email)}</p>
                    <p><b>Username:</b> {System.Net.WebUtility.HtmlEncode(request.Username)}</p>
                    <h1>{otp}</h1>
                    <p>This OTP expires in 5 minutes.</p>
                    <p>Do not share this OTP with anyone.</p>"
                );

                return new AuthResponseDto
                {
                    success = true,
                    message = "A new approval OTP has been sent to the administrator email."
                };
            }
            catch (Exception ex)
            {
                request.IsOtpUsed = true;

                try
                {
                    await requestRepo.UpdateAsync(request);
                }
                catch (Exception updateException)
                {
                    logger.LogError(
                        updateException,
                        "Unable to invalidate resent OTP for RequestId {RequestId}",
                        request.Id);
                }

                logger.LogError(
                    ex,
                    "Resending approval OTP failed for RequestId {RequestId}",
                    request.Id);

                return Failure("Unable to resend approval OTP. Please try again later.");
            }
        }
    }
}
