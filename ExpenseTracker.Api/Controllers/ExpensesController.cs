using System.Security.Claims;
using ExpenseTracker.Api.Data;
using ExpenseTracker.Api.DTOs;
using ExpenseTracker.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Api.Controllers
{
    [ApiController]
    [Route("expenses")]
    [Authorize]
    public class ExpensesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ExpensesController(AppDbContext context)
        {
            _context = context;
        }
        private int GetUserId()
        {
            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.Parse(userIdString!);
        }

        [HttpPost]
        public async Task<IActionResult> CreateExpense([FromBody] CreateExpenseDto request)
        {
            var expense = new Expense
            {
                Amount = request.Amount,
                Description = request.Description,
                Date = request.Date,
                Category = request.Category,
                UserId = GetUserId()
            };

            _context.Expenses.Add(expense);
            await _context.SaveChangesAsync();

            return Ok("Harcama başarıyla eklendi.");
        }

        [HttpGet]
        public async Task<IActionResult> GetExpenses([FromQuery] string? filter, [FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
        {
            int currentUserId = GetUserId();

            var query = _context.Expenses.Where(e => e.UserId == currentUserId).AsQueryable();

            var now = DateTime.UtcNow;

            if (!string.IsNullOrEmpty(filter))
            {
                switch (filter.ToLower())
                {
                    case "past_week":
                        query = query.Where(e => e.Date >= now.AddDays(-7));
                        break;
                    case "past_month":
                        query = query.Where(e => e.Date >= now.AddMonths(-1));
                        break;
                    case "last_3_months":
                        query = query.Where(e => e.Date >= now.AddMonths(-3));
                        break;
                    case "custom":
                        if (startDate.HasValue && endDate.HasValue)
                        {
                            query = query.Where(e => e.Date >= startDate.Value && e.Date <= endDate.Value);
                        }
                        break;
                }
            }

            var expenses = await query.ToListAsync();

            var responseDtos = expenses.Select(e => new ExpenseResponseDto
            {
                Id = e.Id,
                Amount = e.Amount,
                Description = e.Description,
                Date = e.Date,
                Category = e.Category
            }).ToList();

            return Ok(responseDtos);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateExpense(int id, [FromBody] CreateExpenseDto request)
        {
            int currentUserId = GetUserId();

            var expense = await _context.Expenses.FirstOrDefaultAsync(e => e.Id == id && e.UserId == currentUserId);

            if (expense == null)
                return NotFound("Harcama bulunamadı veya bu harcamayı değiştirme yetkiniz yok.");

            expense.Amount = request.Amount;
            expense.Description = request.Description;
            expense.Date = request.Date;
            expense.Category = request.Category;

            await _context.SaveChangesAsync();

            return Ok("Harcama güncellendi.");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteExpense(int id)
        {
            int currentUserId = GetUserId();

            var expense = await _context.Expenses.FirstOrDefaultAsync(e => e.Id == id && e.UserId == currentUserId);

            if (expense == null)
                return NotFound("Harcama bulunamadı veya bu harcamayı silme yetkiniz yok.");

            _context.Expenses.Remove(expense);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}