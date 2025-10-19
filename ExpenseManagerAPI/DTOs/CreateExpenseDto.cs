using System;

namespace ExpenseManagerAPI.DTOs
{
    public class CreateExpenseDto
    {
        public string EmployeeName { get; set; }
        public string ExpenseTitle { get; set; }
        public decimal Amount { get; set; }
        public string Region { get; set; }
        public DateTime Date { get; set; }
    }
}
