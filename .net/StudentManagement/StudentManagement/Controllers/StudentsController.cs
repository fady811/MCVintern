using Microsoft.AspNetCore.Mvc;
using StudentManagement.Dtos;
using StudentManagement.Services;

namespace StudentManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _studentService;

        public StudentsController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        // GET: api/students
        [HttpGet]
        public IActionResult GetAll()
            => Ok(_studentService.GetAll());

        // GET: api/students/{id}
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var student = _studentService.GetById(id);
            return student is null ? NotFound($"Student with Id {id} not found.") : Ok(student);
        }

        // GET: api/students/search?text=...
        [HttpGet("search")]
        public IActionResult Search([FromQuery] string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return BadRequest("Search text is required.");
            var results = _studentService.SearchByText(text).ToList();
            return results.Count == 0
                ? NotFound("No students found matching the search text.")
                : Ok(results);
        }

        // GET: api/students/filter-by-age  (18–22, sorted by age)
        [HttpGet("filter-by-age")]
        public IActionResult FilterByAge()
            => Ok(_studentService.GetBetweenAges18And22());

        // POST: api/students
        [HttpPost]
        public IActionResult Add(CreateStudentDto dto)
        {
            var (result, error) = _studentService.Add(dto);
            if (error is not null) return BadRequest(error);
            return CreatedAtAction(nameof(GetById), new { id = result!.Id }, result);
        }

        // PUT: api/students/{id}
        [HttpPut("{id}")]
        public IActionResult Update(int id, UpdateStudentDto dto)
        {
            var (result, error) = _studentService.Update(id, dto);
            if (result is null && error!.Contains("not found")) return NotFound(error);
            if (error is not null) return BadRequest(error);
            return Ok(result);
        }

        // DELETE: api/students/{id}
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var (success, error) = _studentService.Delete(id);
            if (!success) return NotFound(error);
            return NoContent();
        }
    }
}
