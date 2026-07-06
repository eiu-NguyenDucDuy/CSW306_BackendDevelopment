using BookManagement.Data;
using BookManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CarouselController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public CarouselController(AppDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // READ
        // #1. Get all
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var items = await _context.Carousels
                .Where(c => c.IsActive)
                .OrderBy(c => c.Order)
                .ToListAsync();

            return Ok(items);
        }

        // #2. Get by id
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var item = await _context.Carousels.FindAsync(id);

            if (item == null)
                return NotFound();

            return Ok(item);
        }

        // CREATE
        [HttpPost]
        public async Task<IActionResult> Create(Carousel model)
        {
            model.CreatedDate = DateTime.Now;

            _context.Carousels.Add(model);

            await _context.SaveChangesAsync();

            return Ok(model);
        }

        // UPDATE
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Carousel model)
        {
            var item = await _context.Carousels.FindAsync(id);

            if (item == null)
                return NotFound();

            item.Title = model.Title;
            item.Description = model.Description;
            item.ImageUrl = model.ImageUrl;
            item.LinkUrl = model.LinkUrl;
            item.Order = model.Order;
            item.IsActive = model.IsActive;
            item.UpdatedDate = DateTime.Now;

            await _context.SaveChangesAsync();

            return Ok(item);
        }

        // DELETE
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.Carousels.FindAsync(id);

            if (item == null)
                return NotFound();

            if (!string.IsNullOrEmpty(item.ImageUrl))
            {
                var imagePath = Path.Combine(
                    _environment.WebRootPath,
                    item.ImageUrl.TrimStart('/'));

                if (System.IO.File.Exists(imagePath))
                {
                    System.IO.File.Delete(imagePath);
                }
            }

            _context.Carousels.Remove(item);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Carousel item deleted successfully"
            });
        }
    }
}
