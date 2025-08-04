using BusinessLayer.DTOs;
using BusinessLayer.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace PresentationLayer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _svc;//to perform business logic around students
        private readonly ILogger<StudentsController> _logger;//to write log messages

        public StudentsController(IStudentService svc, ILogger<StudentsController> logger)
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
            _logger.LogInformation("Fetching all students.");
            var result = await _svc.GetAllAsync();
            _logger.LogInformation("Returned {Count} students.", result?.Count() ?? 0);
            return Ok(result);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Get(int id)
        {
            _logger.LogInformation("Fetching student with ID {Id}.", id);
            var s = await _svc.GetByIdAsync(id);
            if (s == null)
            {
                _logger.LogWarning("Student with ID {Id} not found.", id);
                return NotFound();
            }
            _logger.LogInformation("Student with ID {Id} found.", id);
            return Ok(s);
        }

        [HttpGet("department/{department}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ByDepartment(string department)
        {
            _logger.LogInformation("Fetching students in department {Dept}.", department);
            var result = await _svc.GetByDepartmentAsync(department);
            return Ok(result);
        }

        [HttpGet("year/{year}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ByYear(int year)
        {
            _logger.LogInformation("Fetching students in year {Year}.", year);
            var result = await _svc.GetByYearAsync(year);
            return Ok(result);
        }

        [HttpGet("{id}/gpa")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GpaStatus(int id)
        {
            _logger.LogInformation("Getting GPA status for student ID {Id}.", id);
            try
            {
                var status = await _svc.GetGpaStatusAsync(id);
                _logger.LogInformation("GPA status for student ID {Id} is {Status}.", id, status);
                return Ok(new { StudentId = id, Status = status });
            }
            catch (KeyNotFoundException)
            {
                _logger.LogWarning("GPA status request: student ID {Id} not found.", id);
                return NotFound();
            }
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        //FromBody means take the data from the request body and put it into this parameter
        public async Task<IActionResult> Create([FromBody] StudentDto dto)
        {
            _logger.LogInformation("Creating new student with email {Email}.", dto.Email);
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state for creating student: {Errors}.", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                return BadRequest(ModelState);
            }
            try
            {
                var created = await _svc.CreateAsync(dto);
                _logger.LogInformation("Created student with ID {Id}.", created.Id);
                return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning("Conflict creating student: {Message}.", ex.Message);
                return Conflict(new { error = ex.Message });
            }
        }

        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Update(int id, [FromBody] StudentDto dto)
        {
            _logger.LogInformation("Updating student ID {Id}.", id);
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state for updating student ID {Id}.", id);
                return BadRequest(ModelState);
            }
            try
            {
                var ok = await _svc.UpdateAsync(id, dto);
                if (!ok)
                {
                    _logger.LogWarning("Student ID {Id} not found for update.", id);
                    return NotFound();
                }
                _logger.LogInformation("Updated student ID {Id}.", id);
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning("Conflict updating student ID {Id}: {Message}.", id, ex.Message);
                return Conflict(new { error = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Delete(int id)
        {
            _logger.LogInformation("Deleting student ID {Id}.", id);
            var ok = await _svc.DeleteAsync(id);
            if (!ok)
            {
                _logger.LogWarning("Student ID {Id} not found for deletion.", id);
                return NotFound();
            }
            _logger.LogInformation("Deleted student ID {Id}.", id);
            return NoContent();
        }
    }
}
