using StudentManagement.Data;
using StudentManagement.Models;

namespace StudentManagement.Services
{
    public class DepartmentService : IDepartmentService
    {
        private readonly ApplicationDbContext _db;

        public DepartmentService(ApplicationDbContext db)
        {
            _db = db;
        }

        public IEnumerable<Department> GetAll()
            => _db.Departments.ToList();

        public Department? GetById(int id)
            => _db.Departments.Find(id);

        public (Department? result, string? error) Add(Department department)
        {
            // Validate
            if (string.IsNullOrWhiteSpace(department.Name))
                return (null, "Department name is required.");
            if (_db.Departments.Any(d => d.Name == department.Name))
                return (null, $"A department named '{department.Name}' already exists.");

            _db.Departments.Add(department);
            _db.SaveChanges();
            return (department, null);
        }

        public (Department? result, string? error) Update(int id, Department updated)
        {
            var dept = _db.Departments.Find(id);
            if (dept is null)
                return (null, $"Department with Id {id} not found.");

            // Validate
            if (string.IsNullOrWhiteSpace(updated.Name))
                return (null, "Department name is required.");
            if (_db.Departments.Any(d => d.Name == updated.Name && d.Id != id))
                return (null, $"A department named '{updated.Name}' already exists.");

            dept.Name = updated.Name;
            _db.SaveChanges();
            return (dept, null);
        }

        public (bool success, string? error) Delete(int id)
        {
            var dept = _db.Departments.Find(id);
            if (dept is null)
                return (false, $"Department with Id {id} not found.");

            _db.Departments.Remove(dept);
            _db.SaveChanges();
            return (true, null);
        }
    }
}
