using Assignment2.Models;
using Microsoft.AspNetCore.Mvc;

namespace Assignment2.Controllers
{
    [ApiController]
    [Route("api/authors")]
    public class AuthorsController : ControllerBase
    {
        private readonly IAuthorService _authorService;
        public AuthorsController(IAuthorService authorService) => _authorService = authorService;

        // GET api/authors/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Author>> Get(int id)
        {
            var author = await _authorService.GetByIdAsync(id);
            if (author == null)
                return NotFound();
            return Ok(author);
        }

        // GET api/authors
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Author>>> GetAll()
        {
            var authors = await _authorService.GetAllAsync();
            return Ok(authors);
        }

        // POST api/authors
        [HttpPost]
        public async Task<ActionResult<Author>> Create([FromBody] AuthorCreateDto dto)
        {
            var author = new Author
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                DateOfBirth = dto.DateOfBirth,
                Email = dto.Email,
                Biography = dto.Biography
            };

            var created = await _authorService.CreateAsync(author);
            return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
        }

        // PUT api/authors/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, [FromBody] AuthorUpdateDto dto)
        {
            //if (id != dto.Id)
            //    return BadRequest("ID mismatch.");
            var author = await _authorService.GetByIdAsync(id);
            if (author == null) {
                return NotFound();
            }

            var updated = new Author
            {
                //Id = dto.Id,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                DateOfBirth = dto.DateOfBirth,
                Email = dto.Email,
                Biography = dto.Biography
            };

            var success = await _authorService.UpdateAsync(id, updated);
            if (success == null)
                return NotFound();
            return Ok(success);
        }

        // DELETE api/authors/{id}
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var success = await _authorService.DeleteAsync(id);
            if (!success)
                return NotFound();
            return NoContent();
        }
    }

    // DTOs (could be in separate files)
    public class AuthorCreateDto
    {
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public DateTime DateOfBirth { get; set; }
        public string Email { get; set; } = null!;
        public string? Biography { get; set; }
    }

    public class AuthorUpdateDto : AuthorCreateDto
    {
        public int Id { get; set; }
    }
}
