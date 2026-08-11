using StudentManagement.Models;

namespace StudentManagement.Services
{
    public interface IDepartmentService
    {
        IEnumerable<Department> GetAll();
        Department? GetById(int id);
        Department Add(Department department);
        Department? Update(int id, Department department);
        bool Delete(int id);
    }
}
