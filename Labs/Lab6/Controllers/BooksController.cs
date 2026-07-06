using BookManagement.Data;
using BookManagement.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly AppDbContext _context;

        public BooksController(AppDbContext context)
        {
            _context = context;
        }

        // READ
        // Get all
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Book>>> GetAll()
        {
            return await _context.Books.ToListAsync();
        }

        // Get by ID
        [HttpGet("{id}")]
        public async Task<ActionResult<Book>> GetById(int id)
        {
            var book = await _context.Books.FindAsync(id);
            return book == null ? NotFound() : Ok(book);
        }

        // CREATE
        [HttpPost("books")]
        public async Task<ActionResult<Book>> Add(Book book)
        {
            book.BookId = _context.Books.Max(b => b.BookId) + 1;
            _context.Books.Add(book);
            await _context.SaveChangesAsync();
            return Ok(book);
        }

        // UPDATE
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Book book)
        {
            if (id != book.BookId) return BadRequest(new { message = "ID mismatch." });
            _context.Entry(book).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        //DELETE
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null) return NotFound(new { message = "Book not found." });
            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpPost("upload")]
        [Authorize(Policy = "VerifiedEmailOnly")]
        public async Task<IActionResult> UploadBookFiles(IFormFile pdf, IFormFile cover)
        {
            if (pdf == null || cover == null)
                return BadRequest("Files are required.");

            // Handle file upload logic here...
            return Ok(new
            {
                message = "Files uploaded successfully!",
                pdf = pdf.FileName,
                cover = cover.FileName
            });
        }
    }
}