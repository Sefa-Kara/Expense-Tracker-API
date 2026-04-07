using ExpenseTracker.Api.Models;

namespace ExpenseTracker.Api.DTOs
{
    public class ExpenseResponseDto
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public string Description { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public ExpenseCategory Category { get; set; }
    }
}