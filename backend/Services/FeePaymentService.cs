using Claritycodex.DTOs.FeePayment;
using Claritycodex.Interfaces.Repositories;
using Claritycodex.Interfaces.Services;
using Claritycodex.Models;
using Claritycodex.Templates;

namespace Claritycodex.Services
{
    public class FeePaymentService : IFeePaymentService
    {
        private readonly IFeePaymentRepository feepayrepo;
        private readonly INotificationService notificationService;

        public FeePaymentService(IFeePaymentRepository fprepo, INotificationService notservice)
        {
            feepayrepo = fprepo;
            notificationService = notservice;
        }

        public async Task<FeePaymentResponseDto> CreatePaymentAsync(FeePaymentCreateDto dto)
        {
            var fee = await feepayrepo.GetFeeByIdAsync(dto.FeeId);

            if (fee == null)
            {
                return new FeePaymentResponseDto
                {
                    success = false,
                    message = "Fee details not found"
                };
            }

            if (dto.PaidAmount <= 0)
            {
                return new FeePaymentResponseDto
                {
                    success = false,
                    message = "Payment amount must be greater than zero"
                };
            }

            if (string.IsNullOrWhiteSpace(dto.PaymentMethod))
            {
                return new FeePaymentResponseDto
                {
                    success = false,
                    message = "Payment method is required"
                };
            }

            var totalpaid = await feepayrepo.GetTotalPaidByFeeIdAsync(dto.FeeId);
            var balance = fee.Amount - totalpaid;

            if (dto.PaidAmount > balance)
            {
                return new FeePaymentResponseDto
                {
                    success = false,
                    message = $"Payment exceeds the remaining balance of {balance}"
                };
            }

            var payment = new FeePayment
            {
                FeeId = dto.FeeId,
                PaidAmount = dto.PaidAmount,
                PaymentDate = DateTime.Now,
                PaymentMethod = dto.PaymentMethod.Trim(),
                PaymentReference = $"PAY-{Guid.NewGuid().ToString("N")[..8].ToUpper()}",
                Remarks = dto.Remarks
            };

            await feepayrepo.AddAsync(payment);

            var totalPaidAfterPayment = totalpaid + dto.PaidAmount;
            var remainingBalance = fee.Amount - totalPaidAfterPayment;

            foreach (var parentStudent in fee.Student.ParentStudents)
            {
                var parent = parentStudent.Parent;

                if (parent == null || !parent.IsActive)
                    continue;

                string title = "Fee Payment Received";

                string message =
                    $"Payment of {dto.PaidAmount} received for {fee.Student.Name}. " +
                    $"Remaining balance: {remainingBalance}.";

                string[] parameters =
                    WhatsAppNotificationTemplates.FeePaymentConfirmation.GetParameters(
                        dto.PaidAmount.ToString(),
                        fee.Student.Name,
                        fee.CreatedAt.ToString("MMMM yyyy"),
                        payment.PaymentReference,
                        remainingBalance.ToString());

                await notificationService.CreateAsync(
                        parent.UserId,
                        title,
                        message,
                        "FeePayment",
                        WhatsAppNotificationTemplates.FeePaymentConfirmation.Name,
                        WhatsAppNotificationTemplates.LanguageCode,
                        parameters,
                        $"FeePayment:{payment.Id}:User:{parent.UserId}");
            }

            return new FeePaymentResponseDto
            {
                success = true,
                message = "Fee payment saved successfully"
            };
        }

        public async Task<List<FeePaymentDto>> GetAllPaymentsAsync()
        {
            var result = await feepayrepo.GetAllAsync();
            return result.Select(MapToDto).ToList();
        }

        public async Task<List<FeeBalanceDto>> GetFeeBalancesAsync()
        {
            var fees = await feepayrepo.GetAllFeesAsync();
            var paidTotals = await feepayrepo.GetTotalPaidPerFeeAsync();

            return fees.Select(fee =>
            {
                var totalpaid = paidTotals.GetValueOrDefault(fee.Id, 0m);
                return new FeeBalanceDto
                {
                    FeeId = fee.Id,
                    StudentCode = fee.Student.StudentCode,
                    StudentName = fee.Student.Name,
                    FeeTitle = fee.FeeTitle,
                    TotalFee = fee.Amount,
                    TotalPaid = totalpaid,
                    Balance = fee.Amount - totalpaid
                };
            }).ToList();
        }

        public async Task<FeePaymentDto?> GetPaymentByIdAsync(int id)
        {
            var payment = await feepayrepo.GetByIdAsync(id);
            return payment == null ? null : MapToDto(payment);
        }

        public async Task<List<FeePaymentDto>> GetPaymentsByFeeIdAsync(int feeid)
        {
            var payments = await feepayrepo.GetByFeeIdAsync(feeid);
            return payments.Select(MapToDto).ToList();
        }

        public async Task<List<FeePaymentDto>> GetPaymentsByParentIdAsync(int userid)
        {
            var payments = await feepayrepo.GetPaymentsByParentIdAsync(userid);
            return payments.Select(MapToDto).ToList();
        }

        public async Task<List<FeePaymentDto>> GetPaymentsByStudentCodeAsync(string studentcode)
        {
            var payments = await feepayrepo.GetByStudentCodeAsync(studentcode);
            return payments.Select(MapToDto).ToList();
        }

        public async Task<FeePaymentResponseDto> UpdatePaymentAsync(int id, FeePaymentUpdateDto dto)
        {
            var payment = await feepayrepo.GetByIdAsync(id);

            if (payment == null)
            {
                return new FeePaymentResponseDto
                {
                    success = false,
                    message = "Payment record not found"
                };
            }

            if (payment.IsCancelled)
            {
                return new FeePaymentResponseDto
                {
                    success = false,
                    message = "Cancelled payment cannot be updated"
                };
            }

            if (dto.PaidAmount <= 0)
            {
                return new FeePaymentResponseDto
                {
                    success = false,
                    message = "Payment amount must be greater than zero"
                };
            }

            if (string.IsNullOrWhiteSpace(dto.PaymentMethod))
            {
                return new FeePaymentResponseDto
                {
                    success = false,
                    message = "Payment method is required"
                };
            }

            var totalpaid = await feepayrepo.GetTotalPaidByFeeIdAsync(payment.FeeId);

            // Exclude the current payment from the total
            var otherpayments = totalpaid - payment.PaidAmount;
            var balance = payment.Fee.Amount - otherpayments;

            if (dto.PaidAmount > balance)
            {
                return new FeePaymentResponseDto
                {
                    success = false,
                    message = $"Payment exceeds the remaining balance of {balance}"
                };
            }

            payment.PaidAmount = dto.PaidAmount;
            payment.PaymentMethod = dto.PaymentMethod.Trim();
            payment.Remarks = dto.Remarks;

            await feepayrepo.UpdateAsync(payment);

            return new FeePaymentResponseDto
            {
                success = true,
                message = "Fee payment updated successfully"
            };
        }

        public async Task<FeePaymentResponseDto> CancelPaymentAsync(int id, FeePaymentCancelDto dto)
        {
            var payment = await feepayrepo.GetByIdAsync(id);

            if (payment == null)
            {
                return new FeePaymentResponseDto
                {
                    success = false,
                    message = "Payment record not found"
                };
            }

            if (payment.IsCancelled)
            {
                return new FeePaymentResponseDto
                {
                    success = false,
                    message = "Payment is already cancelled"
                };
            }

            if (string.IsNullOrWhiteSpace(dto.CancellationReason))
            {
                return new FeePaymentResponseDto
                {
                    success = false,
                    message = "Cancellation reason is required"
                };
            }

            payment.IsCancelled = true;
            payment.CancellationReason = dto.CancellationReason.Trim();

            await feepayrepo.UpdateAsync(payment);

            return new FeePaymentResponseDto
            {
                success = true,
                message = "Payment cancelled successfully"
            };
        }

        private static FeePaymentDto MapToDto(FeePayment payment) => new()
        {
            Id = payment.Id,
            FeeId = payment.FeeId,
            StudentCode = payment.Fee.Student.StudentCode,
            StudentName = payment.Fee.Student.Name,
            FeeTitle = payment.Fee.FeeTitle,
            FeeAmount = payment.Fee.Amount,
            PaidAmount = payment.PaidAmount,
            PaymentDate = payment.PaymentDate,
            PaymentMethod = payment.PaymentMethod,
            PaymentReference = payment.PaymentReference,
            Remarks = payment.Remarks,
            IsCancelled = payment.IsCancelled,
            CancellationReason = payment.CancellationReason
        };
    }
}
