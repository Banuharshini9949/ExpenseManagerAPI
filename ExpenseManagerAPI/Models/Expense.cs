using System;

namespace ExpenseManagerAPI.Models
{
    public class Expense
    {
        public int Id { get; set; }

        // Non-nullable properties with default values
        public string EmployeeName { get; set; } = string.Empty;
        public string ExpenseTitle { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string Region { get; set; } = string.Empty;
        public string Status { get; set; } = "Pending";
        public DateTime Date { get; set; } = DateTime.Now;
        public string? Comment { get; set; }
    }
}
