using Microsoft.AspNetCore.Mvc;
using NguyenDucDuy_2131200069_Lab3.Models;

namespace NguyenDucDuy_2131200069_Lab3.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private static readonly List<Book> Books = new List<Book>
        {
            new Book{Id=1,Title="Clean Code",Author="Robert C. Martin",Year=2008,Genre="Programming"},
            new Book{Id=2,Title="Pro C# 10 with .NET 6",Author="Andrew Troelsen",Year=2022,Genre="Programming"},
            new Book{Id=3,Title="Clean Architecture",Author="Robert Martin",Year=2018,Genre="Programming"}
        };

        [HttpGet("books")]
        public ActionResult<List<Book>> GetAllBooks()
        {
            return Books;
        }

        [HttpGet("books/{id}")]
        public ActionResult<Book> GetBookById(int id)
        {
            var book = Books.FirstOrDefault(b => b.Id == id);

            if (book == null)
            {
                return NotFound(new { message = $"Invalid book with id {id}." });
            }

            return book;
        }

        [HttpPost("books")]
        public ActionResult<Book> AddBook([FromBody] Book newBook)
        {
            newBook.Id = Books.Max(b => b.Id) + 1;
            Books.Add(newBook);
            return Ok(Books);
        }

        [HttpPut("books/{id}")]
        public ActionResult<Book> UpdateBook(int id, Book updatedBook)
        {
            var exisitingBook = Books.Find(b => b.Id == id);

            if (exisitingBook == null)
            {
                return NotFound(new { message = $"Invalid book with id {id}." });
            }

            exisitingBook.Title = updatedBook.Title;
            exisitingBook.Author = updatedBook.Author;
            exisitingBook.Year = updatedBook.Year;
            exisitingBook.Genre = updatedBook.Genre;

            return Ok(exisitingBook);
        }

        [HttpDelete("books/{id}")]
        public ActionResult<Book> DeleteBook(int id)
        {
            var book = Books.Find(b => b.Id == id);

            if (book == null)
            {
                return NotFound(new { message = $"Invalid book with id {id}." });
            }

            Books.Remove(book);

            return NoContent();
        }
    }
}
