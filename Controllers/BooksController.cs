using Microsoft.AspNetCore.Mvc;

namespace BookApi.Controllers
{
    [ApiController]
    [Route("api/books")]
    public class BooksController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAllBooks()
        {
            var books = new[]
            {
                new BookDto { Id = 1, Title = "Test Book", Author = "Test Author" },
                new BookDto { Id = 2, Title = "Clean Code", Author = "Robert C. Martin" }
            };

            return Ok(books);
        }
    }

    // Simple DTO (so you don't depend on missing Models folder issues)
    public class BookDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Author { get; set; } = "";
    }
}