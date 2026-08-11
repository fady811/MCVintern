using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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
        private readonly ApplicationDbContext _db;

        public DepartmentsController(IDepartmentService departmentService, ApplicationDbContext db)
        {
            _departmentService = departmentService;
            _db = db;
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
            return dept is null ? NotFound($"Department with Id {id} not found.") : Ok(dept);
        }

        // POST: api/departments
        [HttpPost]
        public IActionResult Add(Department department)
        {
            var (result, error) = _departmentService.Add(department);
            if (error is not null) return BadRequest(error);
            return CreatedAtAction(nameof(GetById), new { id = result!.Id }, result);
        }

        // PUT: api/departments/{id}
        [HttpPut("{id}")]
        public IActionResult Update(int id, Department department)
        {
            var (result, error) = _departmentService.Update(id, department);
            if (result is null && error!.Contains("not found")) return NotFound(error);
            if (error is not null) return BadRequest(error);
            return Ok(result);
        }

        // DELETE: api/departments/{id}
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var (success, error) = _departmentService.Delete(id);
            if (!success) return NotFound(error);
            return NoContent();
        }

        // GET: api/departments/statistics
        [HttpGet("statistics")]
        public IActionResult GetStatistics()
        {
            var stats = _db.Departments
                .Select(dept => new
                {
                    DepartmentName   = dept.Name,
                    NumberOfStudents = _db.Students.Count(s => s.DepartmentId == dept.Id),
                    AverageAge       = _db.Students.Where(s => s.DepartmentId == dept.Id).Any()
                                        ? _db.Students.Where(s => s.DepartmentId == dept.Id).Average(s => s.Age)
                                        : 0,
                    OldestAge        = _db.Students.Where(s => s.DepartmentId == dept.Id).Any()
                                        ? _db.Students.Where(s => s.DepartmentId == dept.Id).Max(s => s.Age)
                                        : 0,
                    YoungestAge      = _db.Students.Where(s => s.DepartmentId == dept.Id).Any()
                                        ? _db.Students.Where(s => s.DepartmentId == dept.Id).Min(s => s.Age)
                                        : 0
                })
                .ToList();

            return Ok(stats);
        }

        // GET: api/departments/highest-lowest
        [HttpGet("highest-lowest")]
        public IActionResult GetHighestAndLowest()
        {
            var deptCounts = _db.Departments
                .Select(dept => new
                {
                    dept.Id,
                    dept.Name,
                    StudentCount = _db.Students.Count(s => s.DepartmentId == dept.Id)
                })
                .ToList();

            if (!deptCounts.Any())
                return NotFound("No departments found.");

            int maxCount = deptCounts.Max(d => d.StudentCount);
            int minCount = deptCounts.Min(d => d.StudentCount);

            var highest = deptCounts.Where(d => d.StudentCount == maxCount)
                                    .Select(d => new { d.Name, d.StudentCount });
            var lowest  = deptCounts.Where(d => d.StudentCount == minCount)
                                    .Select(d => new { d.Name, d.StudentCount });

            return Ok(new { Highest = highest, Lowest = lowest });
        }
    }
}
