using BookManagement.Data;
using BookManagement.DTOs;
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
        public IActionResult AddCategory([FromBody] CreateCategoryDto dto)
        {
            var category = new Category
            {
                Name = dto.Name,
                Description = dto.Description,
                IsActive = dto.IsActive,
                Avatar = dto.Avatar,
                CreatedDate = DateTime.Now
            };

            _context.Categories.Add(category);
            _context.SaveChanges();

            return Ok(category);
        }
    }
}
