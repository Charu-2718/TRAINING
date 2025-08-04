// Purpose: HTTP endpoints; delegates rules to the service and maps results to HTTP responses.

using Microsoft.AspNetCore.Mvc;   // ControllerBase, attributes
using Practice1.Models;           // Book model
using Practice1.Services;         // IBookService

namespace Practice1.Controllers // Controllers namespace
{
    //[ApiController]                                 // Enables API-specific behaviors (model binding, 400s, etc.)
    [Route("api/[controller]")]                     // Base route = api/book
    public class BookController : ControllerBase    // Inherits ControllerBase (no views)
    {
        private readonly IBookService _bookService; // Service dependency field
        //readonly means a value cannot be changed after construction, so it's safe to use in methods.
        public BookController(IBookService bookService) 
        {
            _bookService = bookService; // Assign to field
        }

        // IActionResult :An interface that represents any kind of HTTP response a controller can return like json, status codes, etc
        //ActionResult: A class that implements IActionResult.it returns a stusts code and a response body.
        //ActionResult<T> (generic version):Your data type T directly or http response
        // GET: api/book
        [HttpGet] // HTTP GET for list
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult GetAll()//
        {
            var books = _bookService.GetAllBooks(); // Ask service for all books
            return Ok(books); // 200 OK with data
        }

        // GET: api/book/5
        [HttpGet("{id}")] // HTTP GET for single item
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]


        public IActionResult GetById(int id)
        {
            var book = _bookService.GetBookById(id); // Lookup
            if (id <= 0) return BadRequest("Id must be a positive integer."); // 400 if invalid id
            if (book == null) return NotFound("Book not found");     // 404 if doesn't exist
            return Ok(book);                         // 200 OK with the entity
        }

        // POST: api/book
        // Creates a book; client must supply Id, Title, Description (Author optional).
        [HttpPost] // HTTP POST to create
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult Create([FromBody] Book book) //[FromBody] → tells ASP.NET Core to get the value from the request body (usually JSON) and assign it to your parameter.

        {
            // Call service to create and capture validation errors
            var created = _bookService.CreateBook(book, out var error);
            if (created == null) // Creation failed
            {
                // Duplicate Id → Conflict; other validation problems → BadRequest
                if (error.Contains("already exists")) return Conflict(new { message = error }); // 409 Conflict
                return BadRequest(new { message = error }); // 400 Bad Request
            }

            // Success → 201 Created with Location header pointing to GET by id
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        // PUT: api/book/5
        // Updates only Title, Author, Description; Id cannot change.
        [HttpPut("{id}")] // HTTP PUT for full/semantic update
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult Update(int id, [FromBody] Book book) // Route id selects target;Reads data from the request body.
        {
            // Delegate to service; it enforces the "id cannot change" rule
            var updated = _bookService.UpdateBook(id, book);
            if (updated == null) // Update failed
            {
                // If Id mismatch error, return 400; if not found, 404; otherwise 400
                //if (error == "Id cannot be changed.") return BadRequest(new { message = error }); // 400
                //if (error == "Book not found.") return NotFound(new { message = error });         // 404
                return BadRequest(); // Fallback 400
            }

            return Ok(updated); // 200 OK with updated book
        }

        // DELETE: api/book/5
        [HttpDelete("{id}")] // HTTP DELETE to remove
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult Delete(int id)
        {

            var removed = _bookService.DeleteById(id); // to delete
            if (!removed) return NotFound($"There is such with id: {id}");           // 404 if not found
            return Ok($"Book with id {id} is deleted successfully.");                        // 204 on success
        }

        [HttpGet("search")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult Search(//to take parameters from the query string and put it in author variable
            [FromQuery] string author = null)//fromquery helps to take parameters from the query string and put it in author variable
        {
            var results = _bookService.Search(author);
            return Ok(results);
        }
    }
}
