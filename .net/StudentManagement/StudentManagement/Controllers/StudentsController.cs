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

        // GET: api/students/welcome
        [HttpGet("welcome")]
        public IActionResult GetWelcome()
            => Ok("Welcome to Student Management API");

        // GET: api/students
        [HttpGet]
        public IActionResult GetAll()
            => Ok(_studentService.GetAll());

        // GET: api/students/{id}
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var student = _studentService.GetById(id);
            return student is null ? NotFound() : Ok(student);
        }

        // GET: api/students/search?name=...
        [HttpGet("search")]
        public IActionResult SearchByName(string name)
        {
            var results = _studentService.SearchByName(name).ToList();
            return results.Count == 0 ? NotFound("No students found with that name.") : Ok(results);
        }

        // GET: api/students/age-range
        [HttpGet("age-range")]
        public IActionResult GetBetweenAges18And22()
            => Ok(_studentService.GetBetweenAges18And22());

        // POST: api/students
        [HttpPost]
        public IActionResult AddStudent(CreateStudentDto dto)
        {
            var result = _studentService.Add(dto);
            if (result is null)
                return BadRequest($"Department with Id {dto.DepartmentId} does not exist.");

            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        // PUT: api/students/{id}
        [HttpPut("{id}")]
        public IActionResult UpdateStudent(int id, UpdateStudentDto dto)
        {
            // Check student exists first
            var existing = _studentService.GetById(id);
            if (existing is null)
                return NotFound($"Student with Id {id} not found.");

            var result = _studentService.Update(id, dto);
            if (result is null)
                return BadRequest($"Department with Id {dto.DepartmentId} does not exist.");

            return Ok(result);
        }

        // DELETE: api/students/{id}
        [HttpDelete("{id}")]
        public IActionResult DeleteStudent(int id)
        {
            bool deleted = _studentService.Delete(id);
            return deleted ? NoContent() : NotFound();
        }
    }
}
