namespace ExpenseTracker.Api.Models
{
    public class User
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public string PasswordHash { get; set; }
        public List<Expense> Expenses { get; set; } = new List<Expense>();
    }

}