using StudentManagement.Data;
using StudentManagement.Dtos;
using StudentManagement.Models;

namespace StudentManagement.Services
{
    public class StudentService : IStudentService
    {
        // Maps a Student to StudentDetailsDto by resolving the department name
        private StudentDetailsDto ToDetails(Student s)
        {
            var dept = DataStore.Departments.FirstOrDefault(d => d.Id == s.DepartmentId);
            return new StudentDetailsDto
            {
                Id             = s.Id,
                Name           = s.Name,
                Age            = s.Age,
                DepartmentName = dept?.Name ?? "Unknown"
            };
        }

        public IEnumerable<StudentDetailsDto> GetAll()
            => DataStore.Students.Select(ToDetails);

        public StudentDetailsDto? GetById(int id)
        {
            var student = DataStore.Students.FirstOrDefault(s => s.Id == id);
            return student is null ? null : ToDetails(student);
        }

        public StudentDetailsDto? Add(CreateStudentDto dto)
        {
            if (!DataStore.Departments.Any(d => d.Id == dto.DepartmentId))
                return null; // caller should return BadRequest

            int newId = DataStore.Students.Count > 0 ? DataStore.Students.Max(s => s.Id) + 1 : 1;
            var student = new Student
            {
                Id           = newId,
                Name         = dto.Name,
                Age          = dto.Age,
                DepartmentId = dto.DepartmentId
            };
            DataStore.Students.Add(student);
            return ToDetails(student);
        }

        public StudentDetailsDto? Update(int id, UpdateStudentDto dto)
        {
            var student = DataStore.Students.FirstOrDefault(s => s.Id == id);
            if (student is null) return null;

            if (!DataStore.Departments.Any(d => d.Id == dto.DepartmentId))
                return null; // caller must distinguish not-found vs bad-dept via a different mechanism

            student.Name         = dto.Name;
            student.Age          = dto.Age;
            student.DepartmentId = dto.DepartmentId;
            return ToDetails(student);
        }

        public bool Delete(int id)
        {
            var student = DataStore.Students.FirstOrDefault(s => s.Id == id);
            if (student is null) return false;
            DataStore.Students.Remove(student);
            return true;
        }

        public IEnumerable<StudentDetailsDto> SearchByName(string name)
            => DataStore.Students
                        .Where(s => s.Name.Contains(name, StringComparison.OrdinalIgnoreCase))
                        .Select(ToDetails);

        public IEnumerable<StudentDetailsDto> GetBetweenAges18And22()
            => DataStore.Students
                        .Where(s => s.Age >= 18 && s.Age <= 22)
                        .Select(ToDetails);
    }
}
