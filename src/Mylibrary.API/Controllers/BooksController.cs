using Microsoft.AspNetCore.Mvc;
using MyLibrary.Application.DTOs;
using MyLibrary.Application.Services;

namespace MyLibrary.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly BooksService _booksService;

        public BooksController(BooksService booksService)
        {
            _booksService = booksService;
        }

        [HttpPost]
        public IActionResult AddBook([FromBody] BookDTO bookDTO)
        {
            var book = _booksService.AddBook(bookDTO);
            return Ok(book);
        }

        [HttpGet]
        public IActionResult GetBooks()
        {
            return Ok(_booksService.GetBooks());
        }

        [HttpGet("filter")]
        public IActionResult GetBooksByFilter([FromQuery] string? title, [FromQuery] string? author)
        {
            return Ok(_booksService.GetBooksByFilter(title, author));
        }

        [HttpPut("{id:guid}")]
        public IActionResult UpdateBook(Guid id, [FromBody] BookDTO bookDTO)
        {
            var updatedBook = _booksService.UpdateBook(id, bookDTO);
            if (updatedBook is null)
            {
                return NotFound(new { message = "Book not found" });
            }

            return Ok(updatedBook);
        }

        [HttpDelete("{id:guid}")]
        public IActionResult DeleteBook(Guid id)
        {
            var deleted = _booksService.DeleteBook(id);
            if (!deleted)
            {
                return NotFound(new { message = "Book not found" });
            }

            return NoContent();
        }
    }
} 