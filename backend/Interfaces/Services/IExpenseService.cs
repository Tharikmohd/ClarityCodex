using Claritycodex.DTOs.Expenses;

namespace Claritycodex.Interfaces.Services
{
    public interface IExpenseService
    {
        Task<ExpenseDto> CreateExpenseAsync(ExpenseCreateDto dto);
        Task<List<ExpenseDto>> GetAllExpensesAsync();
        Task<ExpenseDto?> GetExpenseByIdAsync(int id);
        Task<ExpenseDto?> UpdateExpenseAsync(int id, ExpenseCreateDto dto);
        Task<bool> DeleteExpenseAsync(int id);
        Task<ExpenseReportDto> GetDailyExpenseReportAsync(DateOnly date);
        Task<ExpenseReportDto> GetMonthlyExpenseReportAsync(int year, int month);
        Task<ExpenseReportDto> GetYearlyExpenseReportAsync(int year);
        Task<List<ExpenseCategoryReportDto>> GetCategoryWiseExpenseReportAsync();
        Task<NetIncomeReportDto> GetDailyNetIncomeAsync(DateOnly date);
        Task<NetIncomeReportDto> GetMonthlyNetIncomeAsync(int year, int month);
        Task<NetIncomeReportDto> GetYearlyNetIncomeAsync(int year);
    }
}