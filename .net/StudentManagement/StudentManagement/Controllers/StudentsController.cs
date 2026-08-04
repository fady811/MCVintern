using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace StudentManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        // GET: api/students/welcome
        [HttpGet("welcome")]
        public IActionResult GetWelcome()
        {
            return Ok("Welcome to Student Management API");
        }


        // In-memory list of students
        private static readonly List<Student> _students = new()
        {
            new Student(1, "Alice Johnson", 20, "Computer Science"),
            new Student(2, "Bob Smith", 22, "Mathematics"),
            new Student(3, "Carol Lee", 19, "Physics")
        };

        // Get All Students
        [HttpGet]
        public ActionResult<IEnumerable<Student>> GetAll()
        {
            return Ok(_students);
        }


        // Get Student By Id
        [HttpGet("{id}")]
        public ActionResult<Student> GetById(int id)
        {
            var student = _students.Find(s => s.Id == id);
            if (student == null)
            {
                return NotFound();
            }
            return Ok(student);
        }


        //search students by name
        [HttpGet("search")]
        public ActionResult<IEnumerable<Student>> SearchByName(string name)
        {
            var students = _students.FindAll(s => s.Name.Contains(name, StringComparison.OrdinalIgnoreCase));
            if (students.Count == 0)
            {
                return NotFound();
            }
            return Ok(students);
        }

        
        //Filter Students By Age 
        [HttpGet("filter_by_age")]
        public ActionResult<IEnumerable<Student>> FilterByAge(int minAge, int maxAge)
        {
            var students = _students.FindAll(s => s.Age >= minAge && s.Age <= maxAge);
            if (students.Count == 0)
            {
                return NotFound();
            }
            return Ok(students);
        }

        // add a new student
        [HttpPost]
        public ActionResult<Student> AddStudent(CreateStudentRequest request)
        {
            int newId = _students.Count > 0 ? _students.Max(s => s.Id) + 1 : 1;
            var student = new Student(newId, request.Name, request.Age, request.DepartmentName);
            _students.Add(student);
            return CreatedAtAction(nameof(GetById), new { id = student.Id }, student);
        }

        // Edit Student In Memory
        [HttpPut("{id}")]
        public ActionResult<Student> UpdateStudent(int id, CreateStudentRequest request)
        {
            var student = _students.Find(s => s.Id == id);
            if (student == null)
            {
                return NotFound();
            }
            var updatedStudent = student with { Name = request.Name, Age = request.Age, DepartmentName = request.DepartmentName };
            _students[_students.IndexOf(student)] = updatedStudent;
            return Ok(updatedStudent);
        }

        // Delete Student In Memory
        [HttpDelete("{id}")]
        public IActionResult DeleteStudent(int id)
        {
            var student = _students.Find(s => s.Id == id);
            if (student == null)
            {
                return NotFound();
            }
            _students.Remove(student);
            return NoContent();
        }



    }

    public sealed record Student(int Id, string Name, int Age, string DepartmentName);

    public sealed record CreateStudentRequest(string Name, int Age, string DepartmentName);
}