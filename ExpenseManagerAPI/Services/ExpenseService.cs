using ExpenseManagerAPI.Data;
using ExpenseManagerAPI.DTOs;
using ExpenseManagerAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace ExpenseManagerAPI.Services
{
    public class ExpenseService
    {
        private readonly ExpenseDbContext _context;

        public ExpenseService(ExpenseDbContext context)
        {
            _context = context;
        }

        // Get all expenses with optional filters
        public async Task<List<Expense>> GetFilteredExpenses(string? status, string? region, DateTime? fromDate, DateTime? toDate)
        {
            var query = _context.Expenses.AsQueryable();

            if (!string.IsNullOrEmpty(status))
                query = query.Where(e => e.Status == status);

            if (!string.IsNullOrEmpty(region))
                query = query.Where(e => e.Region == region);

            if (fromDate.HasValue)
                query = query.Where(e => e.Date >= fromDate.Value);

            if (toDate.HasValue)
                query = query.Where(e => e.Date <= toDate.Value);

            return await query.OrderByDescending(e => e.Date).ToListAsync();
        }

        // Get single expense by Id
        public async Task<Expense?> GetExpenseById(int id) =>
            await _context.Expenses.FindAsync(id);

        // Add new expense
        public async Task<Expense> AddExpense(CreateExpenseDto dto)
        {
            var expense = new Expense
            {
                EmployeeName = dto.EmployeeName,
                ExpenseTitle = dto.ExpenseTitle,
                Amount = dto.Amount,
                Region = dto.Region,
                Date = dto.Date
            };

            _context.Expenses.Add(expense);
            await _context.SaveChangesAsync();
            return expense;
        }

        // Update status (Approve/Reject)
        public async Task<bool> UpdateStatus(int id, string status)
        {
            var expense = await _context.Expenses.FindAsync(id);
            if (expense == null) return false;

            expense.Status = status;
            await _context.SaveChangesAsync();
            return true;
        }

        // Request additional info with comment
        public async Task<bool> RequestInfo(int id, string comment)
        {
            var expense = await _context.Expenses.FindAsync(id);
            if (expense == null) return false;

            expense.Status = "Pending Info";
            expense.Comment = comment;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
