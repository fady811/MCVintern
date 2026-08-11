using Microsoft.AspNetCore.Mvc;
using StudentManagement.Data;
using StudentManagement.Models;
using StudentManagement.Services;

namespace StudentManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DepartmentsController : ControllerBase
    {
        private readonly IDepartmentService _departmentService;

        public DepartmentsController(IDepartmentService departmentService)
        {
            _departmentService = departmentService;
        }

        // GET: api/departments
        [HttpGet]
        public IActionResult GetAll()
            => Ok(_departmentService.GetAll());

        // GET: api/departments/{id}
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var dept = _departmentService.GetById(id);
            return dept is null ? NotFound() : Ok(dept);
        }

        // POST: api/departments
        [HttpPost]
        public IActionResult Add(Department department)
        {
            var created = _departmentService.Add(department);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        // PUT: api/departments/{id}
        [HttpPut("{id}")]
        public IActionResult Update(int id, Department department)
        {
            var updated = _departmentService.Update(id, department);
            return updated is null ? NotFound() : Ok(updated);
        }

        // DELETE: api/departments/{id}
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            bool deleted = _departmentService.Delete(id);
            return deleted ? NoContent() : NotFound();
        }

        // GET: api/departments/statistics
        [HttpGet("statistics")]
        public IActionResult GetStatistics()
        {
            var stats = DataStore.Departments.Select(dept =>
            {
                var students = DataStore.Students.Where(s => s.DepartmentId == dept.Id).ToList();
                return new
                {
                    DepartmentName = dept.Name,
                    NumberOfStudents = students.Count,
                    AverageAge  = students.Count > 0 ? students.Average(s => s.Age) : 0,
                    OldestAge   = students.Count > 0 ? students.Max(s => s.Age) : 0,
                    YoungestAge = students.Count > 0 ? students.Min(s => s.Age) : 0
                };
            });

            return Ok(stats);
        }

        // GET: api/departments/highest-lowest
        [HttpGet("highest-lowest")]
        public IActionResult GetHighestAndLowest()
        {
            var deptCounts = DataStore.Departments.Select(dept => new
            {
                Department       = dept,
                StudentCount     = DataStore.Students.Count(s => s.DepartmentId == dept.Id)
            }).ToList();

            if (!deptCounts.Any())
                return NotFound("No departments found.");

            var highest = deptCounts.MaxBy(d => d.StudentCount)!;
            var lowest  = deptCounts.MinBy(d => d.StudentCount)!;

            return Ok(new
            {
                Highest = new { highest.Department.Name, highest.StudentCount },
                Lowest  = new { lowest.Department.Name,  lowest.StudentCount  }
            });
        }
    }
}
