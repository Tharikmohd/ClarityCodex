using Claritycodex.DTOs.Expenses;
using Claritycodex.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Claritycodex.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "admin, staff")]
    public class ExpenseController : ControllerBase
    {
        private readonly IExpenseService expenseservice;

        public ExpenseController(IExpenseService service)
        {
            expenseservice = service;
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateExpense(ExpenseCreateDto dto)
        {
            var expense = await expenseservice.CreateExpenseAsync(dto);

            return Ok(expense);
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAllExpenses()
        {
            var expenses = await expenseservice.GetAllExpensesAsync();

            return Ok(expenses);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetExpenseById(int id)
        {
            var expense = await expenseservice.GetExpenseByIdAsync(id);

            if (expense == null)
                return NotFound(new { success = false, message = "Expense not found." });

            return Ok(expense);
        }

        [HttpPut("update/{id}")]
        public async Task<IActionResult> UpdateExpense(int id, ExpenseCreateDto dto)
        {
            var expense = await expenseservice.UpdateExpenseAsync(id, dto);

            if (expense == null)
                return NotFound(new { success = false, message = "Expense not found." });

            return Ok(expense);
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteExpense(int id)
        {
            var result = await expenseservice.DeleteExpenseAsync(id);

            if (!result)
                return NotFound(new { success = false, message = "Expense not found." });

            return Ok(new { success = true, message = "Expense deleted successfully." });
        }
    }
}