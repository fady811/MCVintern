using StudentManagement.Data;
using StudentManagement.Models;

namespace StudentManagement.Services
{
    public class DepartmentService : IDepartmentService
    {
        public IEnumerable<Department> GetAll()
            => DataStore.Departments;

        public Department? GetById(int id)
            => DataStore.Departments.FirstOrDefault(d => d.Id == id);

        public Department Add(Department department)
        {
            int newId = DataStore.Departments.Count > 0 ? DataStore.Departments.Max(d => d.Id) + 1 : 1;
            department.Id = newId;
            DataStore.Departments.Add(department);
            return department;
        }

        public Department? Update(int id, Department updated)
        {
            var dept = DataStore.Departments.FirstOrDefault(d => d.Id == id);
            if (dept is null) return null;
            dept.Name = updated.Name;
            return dept;
        }

        public bool Delete(int id)
        {
            var dept = DataStore.Departments.FirstOrDefault(d => d.Id == id);
            if (dept is null) return false;
            DataStore.Departments.Remove(dept);
            return true;
        }
    }
}
