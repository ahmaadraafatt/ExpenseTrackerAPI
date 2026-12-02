using ExpenseTrackerAPI.Data;
using ExpenseTrackerAPI.DTOs;
using ExpenseTrackerAPI.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTrackerAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExpensesController : ControllerBase
    {
        private readonly ApplicationDbContext _dbContext;
        public ExpensesController(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllExpenses(ExpenseCategory? expenseCategory, DateTime? startDate, DateTime? endDate, int pageNumber = 1, int pageSize = 5)
        {
            if (pageNumber < 1 || pageSize < 1 || pageSize > 100)
            {
                return BadRequest("Invalid pagination parameters.");
            }

            var skip = (pageNumber - 1) * pageSize;

            var filteredExpenses = _dbContext.Expenses
                                     .AsNoTracking()
                                     .Where(e => !expenseCategory.HasValue || e.Category == expenseCategory.Value)
                                     .Where(e => !startDate.HasValue || e.Date >= startDate.Value)
                                     .Where(e => !endDate.HasValue || e.Date < endDate.Value.Date.AddDays(1));
            var totalCount = await filteredExpenses.CountAsync();
            var expenses = await filteredExpenses
                                     .OrderBy(e => e.Id)
                                     .Skip(skip)
                                     .Take(pageSize)
                                     .ToListAsync();
            var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);
            return Ok(new { pageNumber, pageSize, totalCount, totalPages, expenses });
        }
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetExpenseById(int id)
        {
            var expense = await _dbContext.Expenses
                                     .AsNoTracking()
                                     .FirstOrDefaultAsync(e => e.Id == id);
            if (expense == null)
            {
                return NotFound();
            }
            return Ok(expense);
        }
        [HttpPost]
        public async Task<IActionResult> CreateExpense([FromBody] ExpenseDTO expenseDTO)
        {
            var expense = new Expense
            {
                Title = expenseDTO.Title,
                Amount = expenseDTO.Amount,
                Description = expenseDTO.Description,
                Category = expenseDTO.Category,
                Date = expenseDTO.Date
            };
            _dbContext.Expenses.Add(expense);
            await _dbContext.SaveChangesAsync();
            return CreatedAtAction(nameof(GetExpenseById), new { id = expense.Id }, expense);
        }
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateExpense(int id, [FromBody] ExpenseDTO expenseDTO)
        {
            var expense = await _dbContext.Expenses.FindAsync(id);
            if (expense == null)
            {
                return NotFound();
            }
            expense.Title = expenseDTO.Title;
            expense.Amount = expenseDTO.Amount;
            expense.Description = expenseDTO.Description;
            expense.Category = expenseDTO.Category;
            expense.Date = expenseDTO.Date;
            await _dbContext.SaveChangesAsync();
            return NoContent();
        }
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteExpense(int id)
        {
            var expense = await _dbContext.Expenses.FindAsync(id);
            if (expense == null)
            {
                return NotFound();
            }
            _dbContext.Expenses.Remove(expense);
            await _dbContext.SaveChangesAsync();
            return NoContent();
        }
        [HttpGet("summary")]
        public async Task<IActionResult> GetExpensesSummary(DateTime? startDate, DateTime? endDate)
        {
            var filteredExpenses = _dbContext.Expenses
                                             .AsNoTracking()
                                             .Where(e => !startDate.HasValue || e.Date >= startDate.Value)
                                             .Where(e => !endDate.HasValue || e.Date < endDate.Value.Date.AddDays(1));
            var expenses = await filteredExpenses
                                           .GroupBy(e => e.Category)
                                           .Select(g => new
                                           {
                                               Category = g.Key,
                                               TotalAmount = g.Sum(e => e.Amount)
                                           })
                                           .ToListAsync();

            var totalExpenses = await filteredExpenses.SumAsync(e => (decimal?)e.Amount) ?? 0;
            return Ok(new { expenses, totalExpenses });
        }
    }
}