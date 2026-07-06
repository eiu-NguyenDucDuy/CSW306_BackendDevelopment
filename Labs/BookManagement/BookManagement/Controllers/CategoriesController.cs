using BookManagement.Data;
using BookManagement.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CategoriesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        [Authorize(Policy = "ManageActiveCategories")]
        public IActionResult AddCategory([FromBody] Category model)
        {
            _context.Categories.Add(model);
            _context.SaveChanges();
            return Ok(model);
        }
    }
}
