using ExpenseManagerAPI.DTOs;
using ExpenseManagerAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseManagerAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExpensesController : ControllerBase
    {
        private readonly ExpenseService _service;

        public ExpensesController(ExpenseService service)
        {
            _service = service;
        }

        // GET: api/expenses?status=Pending&region=India&fromDate=2025-10-01&toDate=2025-10-19
        [HttpGet]
        public async Task<IActionResult> GetExpenses([FromQuery] string? status, [FromQuery] string? region,
            [FromQuery] DateTime? fromDate, [FromQuery] DateTime? toDate)
        {
            var expenses = await _service.GetFilteredExpenses(status, region, fromDate, toDate);
            return Ok(expenses);
        }

        // GET: api/expenses/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetExpenseById(int id)
        {
            var expense = await _service.GetExpenseById(id);
            return expense == null ? NotFound() : Ok(expense);
        }

        // PUT: api/expenses/1/status
        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateStatusDto dto)
        {
            var result = await _service.UpdateStatus(id, dto.Status);
            return result ? Ok() : BadRequest("Update failed");
        }

        // PUT: api/expenses/1/request-info
        [HttpPut("{id}/request-info")]
        public async Task<IActionResult> RequestInfo(int id, [FromBody] RequestInfoDto dto)
        {
            var result = await _service.RequestInfo(id, dto.Comment);
            return result ? Ok() : BadRequest("Failed to add comment");
        }

        // POST: api/expenses
        [HttpPost]
        public async Task<IActionResult> AddExpense([FromBody] CreateExpenseDto dto)
        {
            var created = await _service.AddExpense(dto);
            return CreatedAtAction(nameof(GetExpenseById), new { id = created.Id }, created);
        }
    }
}
