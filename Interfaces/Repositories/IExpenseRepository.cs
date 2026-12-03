using Claritycodex.DTOs.Expenses;
using Claritycodex.Models;

namespace Claritycodex.Interfaces.Repositories
{
    public interface IExpenseRepository
    {
        Task<Expense> AddAsync(Expense expense);
        Task<List<Expense>> GetAllAsync();
        Task<Expense?> GetByIdAsync(int id);
        Task UpdateAsync(Expense expense);
        Task DeleteAsync(Expense expense);
        Task<ExpenseReportDto> GetDailyExpenseReportAsync(DateOnly date);
        Task<ExpenseReportDto> GetMonthlyExpenseReportAsync(int year, int month);
        Task<ExpenseReportDto> GetYearlyExpenseReportAsync(int year);
        Task<List<ExpenseCategoryReportDto>> GetCategoryWiseExpenseReportAsync();
        Task<decimal> GetTotalDailyExpensesAsync(DateOnly date);
        Task<decimal> GetTotalMonthlyExpensesAsync(int year, int month);
        Task<decimal> GetTotalYearlyExpensesAsync(int year);
    }
}