using CSharpTasks.Models;

namespace CSharpTasks.Tasks;

public static class Task22
{
    private static List<Student> _students = new()
    {
        new(1, "Fady",  21, 92f, "CS"),
        new(2, "Sara",  20, 78f, "IS"),
        new(3, "Omar",  22, 85f, "CS"),
        new(4, "Nadia", 19, 67f, "SE"),
        new(5, "Karim", 23, 55f, "IS"),
        new(6, "Dina",  21, 90f, "SE"),
    };

    public static void Run()
    {
        var departments = _students.Select(s => s.DepartmentName).Distinct().OrderBy(d => d).ToList();

        Console.WriteLine("=== Department Statistics ===");
        foreach (var dept in departments)
        {
            var group = _students.Where(s => s.DepartmentName == dept).ToList();
            Console.WriteLine($"\n{dept}:");
            Console.WriteLine($"  Count:        {group.Count}");
            Console.WriteLine($"  Average Age:  {group.Average(s => s.Age):F1}");
            Console.WriteLine($"  Oldest Age:   {group.Max(s => s.Age)}");
            Console.WriteLine($"  Youngest Age: {group.Min(s => s.Age)}");
        }

        var largest = departments.OrderByDescending(d => _students.Count(s => s.DepartmentName == d)).First();
        var smallest = departments.OrderBy(d => _students.Count(s => s.DepartmentName == d)).First();

        Console.WriteLine($"\nDepartment with most students:   {largest} ({_students.Count(s => s.DepartmentName == largest)})");
        Console.WriteLine($"Department with fewest students: {smallest} ({_students.Count(s => s.DepartmentName == smallest)})");
    }
}

