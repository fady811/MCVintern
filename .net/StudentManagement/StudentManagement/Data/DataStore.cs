using StudentManagement.Models;

namespace StudentManagement.Data
{
    // Shared in-memory store so both services access the same lists
    public static class DataStore
    {
        public static List<Department> Departments { get; } = new()
        {
            new Department { Id = 1, Name = "IT" },
            new Department { Id = 2, Name = "HR" },
            new Department { Id = 3, Name = "Finance" },
            new Department { Id = 4, Name = "Sales" }
        };

        public static List<Student> Students { get; } = new()
        {
            new Student { Id = 1, Name = "Alice Johnson", Age = 20, DepartmentId = 1 },
            new Student { Id = 2, Name = "Bob Smith",    Age = 22, DepartmentId = 2 },
            new Student { Id = 3, Name = "Carol Lee",    Age = 19, DepartmentId = 3 }
        };
    }
}
