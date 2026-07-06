using BookManagement.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoansController : ControllerBase
    {
        private readonly AppDbContext _context;

        public LoansController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("history")]
        [Authorize(Policy = "MinimumMembership")]
        public IActionResult GetLoanHistory()
        {
            var email = User.Identity?.Name;

            var user = _context.Users.FirstOrDefault(u => u.Email == email);

            var loans = _context.Loans
                .Where(l => l.UserId == user.UserId)
                .ToList();

            return Ok(loans);
        }
    }
}
