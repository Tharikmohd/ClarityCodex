using Claritycodex.DTOs.Expenses;
using Claritycodex.Interfaces.Repositories;
using Claritycodex.Interfaces.Services;
using Claritycodex.Models;

namespace Claritycodex.Services
{
    public class ExpenseService : IExpenseService
    {
        private readonly IExpenseRepository expenserepo;
        private readonly IFeePaymentRepository feepayrepo;

        public ExpenseService(IExpenseRepository repo, IFeePaymentRepository feerepo)
        {
            expenserepo = repo;
            feepayrepo = feerepo;
        }

        public async Task<ExpenseDto> CreateExpenseAsync(ExpenseCreateDto dto)
        {
            if (dto.Amount <= 0)
            {
                throw new ArgumentException("Expense amount must be greater than zero.");
            }

            var expense = new Expense
            {
                ExpenseTitle = dto.ExpenseTitle,
                Category = dto.Category,
                Amount = dto.Amount,
                ExpenseDate = dto.ExpenseDate,
                PaymentMethod = dto.PaymentMethod,
                Remarks = dto.Remarks
            };

            var created = await expenserepo.AddAsync(expense);

            return MapToDto(created);
        }

        public async Task<List<ExpenseDto>> GetAllExpensesAsync()
        {
            var expenses = await expenserepo.GetAllAsync();

            return expenses.Select(MapToDto).ToList();
        }

        public async Task<ExpenseDto?> GetExpenseByIdAsync(int id)
        {
            var expense = await expenserepo.GetByIdAsync(id);

            if (expense == null)
                return null;

            return MapToDto(expense);
        }

        public async Task<ExpenseDto?> UpdateExpenseAsync(int id, ExpenseCreateDto dto)
        {
            var expense = await expenserepo.GetByIdAsync(id);

            if (expense == null)
                return null;

            if (dto.Amount <= 0)
            {
                throw new ArgumentException("Expense amount must be greater than zero.");
            }

            expense.ExpenseTitle = dto.ExpenseTitle;
            expense.Category = dto.Category;
            expense.Amount = dto.Amount;
            expense.ExpenseDate = dto.ExpenseDate;
            expense.PaymentMethod = dto.PaymentMethod;
            expense.Remarks = dto.Remarks;

            await expenserepo.UpdateAsync(expense);

            return MapToDto(expense);
        }

        public async Task<bool> DeleteExpenseAsync(int id)
        {
            var expense = await expenserepo.GetByIdAsync(id);

            if (expense == null)
                return false;

            await expenserepo.DeleteAsync(expense);

            return true;
        }

        private static ExpenseDto MapToDto(Expense expense)
        {
            return new ExpenseDto
            {
                Id = expense.Id,
                ExpenseTitle = expense.ExpenseTitle,
                Category = expense.Category,
                Amount = expense.Amount,
                ExpenseDate = expense.ExpenseDate,
                PaymentMethod = expense.PaymentMethod,
                Remarks = expense.Remarks,
                CreatedAt = expense.CreatedAt
            };
        }

        public async Task<ExpenseReportDto> GetDailyExpenseReportAsync(DateOnly date)
        {
            var report = await expenserepo.GetDailyExpenseReportAsync(date);

            if (report.TotalTransactions == 0)
            {
                report.Success = false;
                report.Message = "No expenses found for this date.";
                return report;
            }

            report.Success = true;
            report.Message = "Daily expense report retrieved successfully.";

            return report;
        }

        public async Task<ExpenseReportDto> GetMonthlyExpenseReportAsync(int year, int month)
        {
            if (month < 1 || month > 12)
            {
                throw new ArgumentException("Month must be between 1 and 12.");
            }

            if (year < 2000)
            {
                throw new ArgumentException("Invalid year.");
            }

            var report = await expenserepo.GetMonthlyExpenseReportAsync(year, month);

            if (report.TotalTransactions == 0)
            {
                report.Success = false;
                report.Message = "No expenses found for this month.";
                return report;
            }

            report.Success = true;
            report.Message = "Monthly expense report retrieved successfully.";

            return report;
        }

        public async Task<ExpenseReportDto> GetYearlyExpenseReportAsync(int year)
        {
            if (year < 2000)
            {
                throw new ArgumentException("Invalid year.");
            }

            var report = await expenserepo.GetYearlyExpenseReportAsync(year);

            if (report.TotalTransactions == 0)
            {
                report.Success = false;
                report.Message = "No expenses found for this year.";
                return report;
            }

            report.Success = true;
            report.Message = "Yearly expense report retrieved successfully.";

            return report;
        }

        public async Task<List<ExpenseCategoryReportDto>> GetCategoryWiseExpenseReportAsync()
        {
            var report = await expenserepo.GetCategoryWiseExpenseReportAsync();

            return report;
        }

        public async Task<NetIncomeReportDto> GetDailyNetIncomeAsync(DateOnly date)
        {
            var collection = await feepayrepo.GetTotalDailyCollectionAsync(date);

            var expenses = await expenserepo.GetTotalDailyExpensesAsync(date);

            var netIncome = collection - expenses;

            return new NetIncomeReportDto
            {
                Success = true,
                Message = "Daily net income report retrieved successfully.",
                TotalCollection = collection,
                TotalExpenses = expenses,
                NetIncome = netIncome
            };
        }

        public async Task<NetIncomeReportDto> GetMonthlyNetIncomeAsync(int year, int month)
        {
            if (month < 1 || month > 12)
                throw new ArgumentException("Month must be between 1 and 12.");

            if (year < 2000)
                throw new ArgumentException("Invalid year.");

            var collection = await feepayrepo.GetTotalMonthlyCollectionAsync(year, month);

            var expenses = await expenserepo.GetTotalMonthlyExpensesAsync(year, month);

            var netIncome = collection - expenses;

            return new NetIncomeReportDto
            {
                Success = true,
                Message = "Monthly net income report retrieved successfully.",
                TotalCollection = collection,
                TotalExpenses = expenses,
                NetIncome = netIncome
            };
        }

        public async Task<NetIncomeReportDto> GetYearlyNetIncomeAsync(int year)
        {
            if (year < 2000)
                throw new ArgumentException("Invalid year.");

            var collection = await feepayrepo.GetTotalYearlyCollectionAsync(year);

            var expenses = await expenserepo.GetTotalYearlyExpensesAsync(year);

            var netIncome = collection - expenses;

            return new NetIncomeReportDto
            {
                Success = true,
                Message = "Yearly net income report retrieved successfully.",
                TotalCollection = collection,
                TotalExpenses = expenses,
                NetIncome = netIncome
            };
        }
    }
}