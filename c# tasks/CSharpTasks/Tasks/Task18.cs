namespace CSharpTasks.Tasks;

public abstract class Report
{
    public abstract void PrintReport();
}

public interface ISearchable
{
    void Search(string keyword);
}

public class StudentReport : Report, ISearchable
{
    private readonly List<StudentT16> _students;

    public StudentReport(List<StudentT16> students)
    {
        _students = students;
    }

    public override void PrintReport()
    {
        Console.WriteLine("=== Student Report ===");
        foreach (var s in _students)
            s.DisplayInfo();
    }

    public void Search(string keyword)
    {
        Console.WriteLine($"\nSearch results for '{keyword}':");
        var results = _students.Where(s =>
            s.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
            s.DepartmentName.Contains(keyword, StringComparison.OrdinalIgnoreCase));

        bool found = false;
        foreach (var s in results)
        {
            s.DisplayInfo();
            found = true;
        }
        if (!found) Console.WriteLine("  No students found.");
    }
}

public static class Task18
{
    public static void Run()
    {
        var students = new List<StudentT16>
        {
            new(1, "Fady Botrus", 21, 92f, "Computer Science"),
            new(2, "Sara Hassan", 20, 78f, "Information Systems"),
            new(3, "Omar CS", 22, 85f, "Computer Science")
        };

        var report = new StudentReport(students);
        report.PrintReport();
        report.Search("Computer");
        report.Search("Sara");
    }
}

