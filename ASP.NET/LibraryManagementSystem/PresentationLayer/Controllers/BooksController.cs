using Assignment2.Models;
using Assignment2.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Assignment2.Controllers
{
    [ApiController]
    [Route("api/books")]
    public class BooksController : ControllerBase
    {
        private readonly IBookService _bookService;
        public BooksController(IBookService bookService) => _bookService = bookService;

        // GET api/books/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Book>> Get(int id)
        {
            var book = await _bookService.GetByIdAsync(id);
            if (book == null)
                return NotFound();
            return Ok(book);
        }

        // GET api/books
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Book>>> GetAll()
        {
            var books = await _bookService.GetAllAsync();
            return Ok(books);
        }

        // POST api/books
        [HttpPost]
        public async Task<ActionResult<Book>> Create([FromBody] BookCreateDto dto)
        {
            try
            {
                var book = new Book
                {
                    Title = dto.Title,
                    Isbn = dto.Isbn,
                    Pages = dto.Pages,
                    PublishedDate = dto.PublishedDate,
                    Price = dto.Price,
                    IsAvailable = dto.IsAvailable,
                    AuthorId = dto.AuthorId
                };

                var created = await _bookService.CreateAsync(book);
                return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // PUT api/books/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, [FromBody] BookUpdateDto dto)
        {
            if (id != dto.Id)
                return BadRequest("ID mismatch.");

            try
            {
                var updated = new Book
                {
                    Id = dto.Id,
                    Title = dto.Title,
                    Isbn = dto.Isbn,
                    Pages = dto.Pages,
                    PublishedDate = dto.PublishedDate,
                    Price = dto.Price,
                    IsAvailable = dto.IsAvailable,
                    AuthorId = dto.AuthorId
                };

                var success = await _bookService.UpdateAsync(id, updated);
                if (!success)
                    return NotFound();
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (ArgumentException)
            {
                return BadRequest("ID mismatch.");
            }
        }

        // DELETE api/books/{id}
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var success = await _bookService.DeleteAsync(id);
            if (!success)
                return NotFound();
            return NoContent();
        }
    }

    // DTOs (could be in separate files)
    public class BookCreateDto
    {
        public string Title { get; set; } = null!;
        public string Isbn { get; set; } = null!;
        public int Pages { get; set; }
        public DateTime PublishedDate { get; set; }
        public decimal Price { get; set; }
        public bool IsAvailable { get; set; }
        public int AuthorId { get; set; }
    }

    public class BookUpdateDto : BookCreateDto
    {
        public int Id { get; set; }
    }
}
