namespace ExpenseTracker.Api.Models
{
    public class Expense
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public string Description { get; set; } = string.Empty;
        public DateTime Date { get; set; } = DateTime.UtcNow;
        public ExpenseCategory Category { get; set; }
        public int UserId { get; set; }
        public User User { get; set; } = null!;
    }

}