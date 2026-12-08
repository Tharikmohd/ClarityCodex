using Claritycodex.DTOs.FeePayment;

namespace Claritycodex.Interfaces.Services
{
    public interface IFeePaymentService
    {
        Task<FeePaymentResponseDto> CreatePaymentAsync(FeePaymentCreateDto dto);
        Task<List<FeePaymentDto>> GetAllPaymentsAsync();
        Task<List<FeePaymentDto>> GetPaymentsByFeeIdAsync(int feeid);
        Task<FeePaymentDto?> GetPaymentByIdAsync(int id);
        Task<List<FeePaymentDto>> GetPaymentsByStudentCodeAsync(string studentcode);
        Task<List<FeeBalanceDto>> GetFeeBalancesAsync();
        Task<List<FeePaymentDto>> GetPaymentsByParentIdAsync(int userid);
        Task<FeePaymentResponseDto> UpdatePaymentAsync(int id, FeePaymentUpdateDto dto);
        Task<FeePaymentResponseDto> CancelPaymentAsync(int id, FeePaymentCancelDto dto);
    }
}