using StudentManagement.Models;

namespace StudentManagement.Services
{
    public interface IDepartmentService
    {
        IEnumerable<Department> GetAll();
        Department? GetById(int id);
        (Department? result, string? error) Add(Department department);
        (Department? result, string? error) Update(int id, Department department);
        (bool success, string? error) Delete(int id);
    }
}
