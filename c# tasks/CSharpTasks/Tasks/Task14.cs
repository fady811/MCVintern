namespace CSharpTasks.Tasks;

public class DepartmentT14
{
    public int Id { get; set; }
    public string Name { get; set; }

    public DepartmentT14(int id, string name)
    {
        Id = id;
        Name = name;
    }
}

public class StudentT14
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int DepartmentId { get; set; }

    public StudentT14(int id, string name, int departmentId)
    {
        Id = id;
        Name = name;
        DepartmentId = departmentId;
    }
}

public static class Task14
{
    public static void Run()
    {
        var departments = new List<DepartmentT14>
        {
            new(1, "Computer Science"),
            new(2, "Information Systems"),
            new(3, "Software Engineering")
        };

        var students = new List<StudentT14>
        {
            new(1, "Fady Botrus", 1),
            new(2, "Sara Ahmed", 2),
            new(3, "Omar Hassan", 1),
            new(4, "Nadia Samir", 3)
        };

        Console.WriteLine("Students with Departments:");
        foreach (var student in students)
        {
            var dept = departments.FirstOrDefault(d => d.Id == student.DepartmentId);
            Console.WriteLine($"  {student.Name} -> {dept?.Name ?? "Unknown"}");
        }
    }
}

