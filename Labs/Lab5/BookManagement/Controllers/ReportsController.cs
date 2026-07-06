using BookManagement.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ReportsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("top-borrowed")]
        [Authorize(Policy = "AdminOrLibrarian")]
        public IActionResult GetTopBorrowedBooks()
        {
            var report = new
            {
                message = "Top borrowed books report",
                generatedAt = DateTime.Now
            };

            return Ok(report);
        }
    }
}
