using BusinessLayer.DTOs;
using BusinessLayer.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace PresentationLayer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CoursesController : ControllerBase
    {
        private readonly ICourseService _svc;//to perform business logic around courses
        private readonly ILogger<CoursesController> _logger;//to write log messages

        public CoursesController(ICourseService svc, ILogger<CoursesController> logger)
        {
            _svc = svc;
            _logger = logger;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]

        //Marks a method so it can use await inside it
        //This allows the method to be asynchronous, meaning it can perform non-blocking operations
        //await: Tells the program
        //Pause this method here, let other work run, and come back to finish when the awaited task is done
        public async Task<IActionResult> GetAll()
        {
            _logger.LogInformation("Fetching all courses.");
            var result = await _svc.GetAllAsync();
            _logger.LogInformation("Returned courses.");
            return Ok(result);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Get(int id)
        {
            _logger.LogInformation("Fetching course with ID {Id}.", id);
            
            var c = await _svc.GetByIdAsync(id);
            if (c == null)
            {
                _logger.LogWarning("Course with ID {Id} not found.", id);
                return NotFound();
            }
            _logger.LogInformation("Course with ID {Id} found.", id);
            return Ok(c);
        }

        [HttpGet("department/{department}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ByDepartment(string department)
        {
            _logger.LogInformation("Fetching courses in department {Dept}.", department);
            var result = await _svc.GetByDepartmentAsync(department);
            return Ok(result);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        //FromBody means take the data from the request body and put it into this parameter
        public async Task<IActionResult> Create([FromBody] CourseDto dto)
        {
            _logger.LogInformation("Creating course with code {Code}.", dto.CourseCode);
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state for creating course: {Errors}.", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                return BadRequest(ModelState);
            }
            try
            {
                var created = await _svc.CreateAsync(dto);
                _logger.LogInformation("Created course with ID {Id}.", created.Id);
                return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning("Conflict creating course: {Message}.", ex.Message);
                return Conflict(new { error = ex.Message });
            }
        }

        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Update(int id, [FromBody] CourseDto dto)
        {
            
            _logger.LogInformation("Updating course ID {Id}.", id);
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state for updating course ID {Id}.", id);
                return BadRequest(ModelState);
            }
            try
            {
                var ok = await _svc.UpdateAsync(id, dto);
                if (!ok)
                {
                    _logger.LogWarning("Course ID {Id} not found for update.", id);
                    return NotFound();
                }
                _logger.LogInformation("Updated course ID {Id}.", id);
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning("Conflict updating course ID {Id}: {Message}.", id, ex.Message);
                return Conflict(new { error = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Delete(int id)
        {
            _logger.LogInformation("Deleting course ID {Id}.", id);
            var ok = await _svc.DeleteAsync(id);
            if (!ok)
            {
                _logger.LogWarning("Course ID {Id} not found for deletion.", id);
                return NotFound();
            }
            _logger.LogInformation("Deleted course ID {Id}.", id);
            return NoContent();//operation success nothing to return
        }
    }
}
