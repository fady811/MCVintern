using Microsoft.EntityFrameworkCore;
using StudentManagement.Data;
using StudentManagement.Dtos;
using StudentManagement.Models;

namespace StudentManagement.Services
{
    public class StudentService : IStudentService
    {
        private readonly ApplicationDbContext _db;

        public StudentService(ApplicationDbContext db)
        {
            _db = db;
        }

        // Project Student + Department join to StudentDetailsDto
        private IQueryable<StudentDetailsDto> ProjectToDto()
            => _db.Students
                  .Include(s => s.Department)
                  .Select(s => new StudentDetailsDto
                  {
                      Id             = s.Id,
                      Name           = s.Name,
                      Age            = s.Age,
                      DepartmentName = s.Department != null ? s.Department.Name : "Unknown"
                  });

        public IEnumerable<StudentDetailsDto> GetAll()
            => ProjectToDto().ToList();

        public StudentDetailsDto? GetById(int id)
            => ProjectToDto().FirstOrDefault(s => s.Id == id);

        public (StudentDetailsDto? result, string? error) Add(CreateStudentDto dto)
        {
            // Validate
            if (string.IsNullOrWhiteSpace(dto.Name))
                return (null, "Name is required.");
            if (dto.Age < 18 || dto.Age > 60)
                return (null, "Age must be between 18 and 60.");
            if (!_db.Departments.Any(d => d.Id == dto.DepartmentId))
                return (null, $"Department with Id {dto.DepartmentId} does not exist.");

            var student = new Student
            {
                Name         = dto.Name,
                Age          = dto.Age,
                DepartmentId = dto.DepartmentId
            };
            _db.Students.Add(student);
            _db.SaveChanges();

            return (GetById(student.Id), null);
        }

        public (StudentDetailsDto? result, string? error) Update(int id, UpdateStudentDto dto)
        {
            var student = _db.Students.Find(id);
            if (student is null)
                return (null, $"Student with Id {id} not found.");

            // Validate
            if (string.IsNullOrWhiteSpace(dto.Name))
                return (null, "Name is required.");
            if (dto.Age < 18 || dto.Age > 60)
                return (null, "Age must be between 18 and 60.");
            if (!_db.Departments.Any(d => d.Id == dto.DepartmentId))
                return (null, $"Department with Id {dto.DepartmentId} does not exist.");

            student.Name         = dto.Name;
            student.Age          = dto.Age;
            student.DepartmentId = dto.DepartmentId;
            _db.SaveChanges();

            return (GetById(student.Id), null);
        }

        public (bool success, string? error) Delete(int id)
        {
            var student = _db.Students.Find(id);
            if (student is null)
                return (false, $"Student with Id {id} not found.");

            _db.Students.Remove(student);
            _db.SaveChanges();
            return (true, null);
        }

        // Search by student name OR department name (Task 10)
        public IEnumerable<StudentDetailsDto> SearchByText(string text)
            => _db.Students
                  .Include(s => s.Department)
                  .Where(s => s.Name.Contains(text) ||
                              (s.Department != null && s.Department.Name.Contains(text)))
                  .Select(s => new StudentDetailsDto
                  {
                      Id             = s.Id,
                      Name           = s.Name,
                      Age            = s.Age,
                      DepartmentName = s.Department != null ? s.Department.Name : "Unknown"
                  })
                  .ToList();

        // Filter ages 18-22, sorted by age (Task 11)
        public IEnumerable<StudentDetailsDto> GetBetweenAges18And22()
            => _db.Students
                  .Include(s => s.Department)
                  .Where(s => s.Age >= 18 && s.Age <= 22)
                  .OrderBy(s => s.Age)
                  .Select(s => new StudentDetailsDto
                  {
                      Id             = s.Id,
                      Name           = s.Name,
                      Age            = s.Age,
                      DepartmentName = s.Department != null ? s.Department.Name : "Unknown"
                  })
                  .ToList();
    }
}
