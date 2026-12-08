using Claritycodex.Data;
using Claritycodex.DTOs.Expenses;
using Claritycodex.Interfaces.Repositories;
using Claritycodex.Models;
using Microsoft.EntityFrameworkCore;


namespace Claritycodex.Repositories
{
    public class ExpenseRepository : IExpenseRepository
    {
        private readonly AppDbContext appdb;
        public ExpenseRepository(AppDbContext dbcontext)
        {
            appdb = dbcontext;
        }
        public async Task<Expense> AddAsync(Expense expense)
        {
            await appdb.expense.AddAsync(expense);
            await appdb.SaveChangesAsync();

            return expense;
        }

        public async Task<List<Expense>> GetAllAsync()
        {
            return await appdb.expense.OrderByDescending(e => e.ExpenseDate).ToListAsync();
        }

        public async Task<Expense?> GetByIdAsync(int id)
        {
            return await appdb.expense.FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task UpdateAsync(Expense expense)
        {
            appdb.expense.Update(expense);
            await appdb.SaveChangesAsync();
        }

        public async Task DeleteAsync(Expense expense)
        {
            appdb.expense.Remove(expense);
            await appdb.SaveChangesAsync();
        }

        public async Task<ExpenseReportDto> GetDailyExpenseReportAsync(DateOnly date)
        {
            var expenses = await appdb.expense.Where(e => e.ExpenseDate == date).ToListAsync();

            return new ExpenseReportDto
            {
                TotalExpenses = expenses.Sum(e => e.Amount),
                TotalTransactions = expenses.Count
            };
        }

        public async Task<ExpenseReportDto> GetMonthlyExpenseReportAsync(int year, int month)
        {
            var expenses = await appdb.expense.Where(e => e.ExpenseDate.Year == year &&
                            e.ExpenseDate.Month == month).ToListAsync();

            return new ExpenseReportDto
            {
                TotalExpenses = expenses.Sum(e => e.Amount),
                TotalTransactions = expenses.Count
            };
        }

        public async Task<ExpenseReportDto> GetYearlyExpenseReportAsync(int year)
        {
            var expenses = await appdb.expense.Where(e => e.ExpenseDate.Year == year).ToListAsync();

            return new ExpenseReportDto
            {
                TotalExpenses = expenses.Sum(e => e.Amount),
                TotalTransactions = expenses.Count
            };
        }

        public async Task<List<ExpenseCategoryReportDto>> GetCategoryWiseExpenseReportAsync()
        {
            var report = await appdb.expense
                .GroupBy(e => e.Category)
                .Select(g => new ExpenseCategoryReportDto
                {
                    Category = g.Key,
                    TotalExpenses = g.Sum(e => e.Amount),
                    TotalTransactions = g.Count()
                })
                .ToListAsync();

            return report;
        }

        public async Task<decimal> GetTotalDailyExpensesAsync(DateOnly date)
        {
            return await appdb.expense
                .Where(e => e.ExpenseDate == date)
                .SumAsync(e => (decimal?)e.Amount) ?? 0;
        }
        public async Task<decimal> GetTotalMonthlyExpensesAsync(int year, int month)
        {
            return await appdb.expense
                .Where(e => e.ExpenseDate.Year == year &&
                            e.ExpenseDate.Month == month)
                .SumAsync(e => (decimal?)e.Amount) ?? 0;
        }

        public async Task<decimal> GetTotalYearlyExpensesAsync(int year)
        {
            return await appdb.expense
                .Where(e => e.ExpenseDate.Year == year)
                .SumAsync(e => (decimal?)e.Amount) ?? 0;
        }
    }
}
