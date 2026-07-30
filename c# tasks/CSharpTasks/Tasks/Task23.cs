using CSharpTasks.Models;

namespace CSharpTasks.Tasks;

public static class Task23
{
    private static List<Student> _students = new();
    private static int _nextId = 1;
    private static readonly string FilePath = "students.txt";

    public static void Run()
    {
        LoadFromFile();

        while (true)
        {
            Console.WriteLine("\n=== Student Menu (with File Storage) ===");
            Console.WriteLine("1. Add Student");
            Console.WriteLine("2. Show All Students");
            Console.WriteLine("3. Search Student");
            Console.WriteLine("4. Edit Student");
            Console.WriteLine("5. Delete Student");
            Console.WriteLine("6. Department Statistics");
            Console.WriteLine("7. Exit");
            Console.Write("Select: ");

            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1": AddStudent(); break;
                case "2": ShowAll(); break;
                case "3": SearchStudent(); break;
                case "4": EditStudent(); break;
                case "5": DeleteStudent(); break;
                case "6": ShowStatistics(); break;
                case "7": return;
                default: Console.WriteLine("Invalid option."); break;
            }
        }
    }

    static void LoadFromFile()
    {
        if (!File.Exists(FilePath)) return;

        _students.Clear();
        foreach (var line in File.ReadAllLines(FilePath))
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            var student = Student.FromFileLine(line);
            if (student != null)
            {
                _students.Add(student);
                if (student.Id >= _nextId) _nextId = student.Id + 1;
            }
        }
        Console.WriteLine($"Loaded {_students.Count} student(s) from file.");
    }

    static void SaveToFile()
    {
        File.WriteAllLines(FilePath, _students.Select(s => s.ToFileLine()));
    }

    static void AddStudent()
    {
        Console.Write("Name: ");
        string name = Console.ReadLine()?.Trim() ?? "";

        Console.Write("Age: ");
        if (!int.TryParse(Console.ReadLine(), out int age)) { Console.WriteLine("Invalid age."); return; }

        Console.Write("Grade (0-100): ");
        if (!float.TryParse(Console.ReadLine(), out float grade)) { Console.WriteLine("Invalid grade."); return; }

        Console.Write("Department: ");
        string dept = Console.ReadLine()?.Trim() ?? "";

        Console.WriteLine("Status (1=Active, 2=Graduated, 3=Suspended): ");
        string sc = Console.ReadLine() ?? "1";
        Status status = sc switch { "2" => Status.Graduated, "3" => Status.Suspended, _ => Status.Active };

        try
        {
            _students.Add(new Student(_nextId++, name, age, grade, dept, status));
            SaveToFile();
            Console.WriteLine("Student added and saved.");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    static void ShowAll()
    {
        if (_students.Count == 0) { Console.WriteLine("No students."); return; }
        foreach (var s in _students) s.DisplayInfo();
    }

    static void SearchStudent()
    {
        Console.Write("Search by name or department: ");
        string keyword = Console.ReadLine()?.Trim() ?? "";

        var results = _students.Where(s =>
            s.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
            s.DepartmentName.Contains(keyword, StringComparison.OrdinalIgnoreCase)).ToList();

        if (results.Count == 0) Console.WriteLine("No students found.");
        else results.ForEach(s => s.DisplayInfo());
    }

    static void EditStudent()
    {
        Console.Write("Enter student ID to edit: ");
        if (!int.TryParse(Console.ReadLine(), out int id)) { Console.WriteLine("Invalid ID."); return; }
        var student = _students.FirstOrDefault(s => s.Id == id);
        if (student == null) { Console.WriteLine("Student not found."); return; }

        Console.Write($"New name [{student.Name}]: ");
        string name = Console.ReadLine()?.Trim() ?? "";
        if (!string.IsNullOrEmpty(name)) student.Name = name;

        Console.Write($"New age [{student.Age}]: ");
        string ageStr = Console.ReadLine()?.Trim() ?? "";
        if (!string.IsNullOrEmpty(ageStr) && int.TryParse(ageStr, out int age))
        {
            try { student.Age = age; } catch (ArgumentException ex) { Console.WriteLine(ex.Message); }
        }

        Console.Write($"New grade [{student.Grade}]: ");
        string gradeStr = Console.ReadLine()?.Trim() ?? "";
        if (!string.IsNullOrEmpty(gradeStr) && float.TryParse(gradeStr, out float grade))
        {
            try { student.Grade = grade; } catch (ArgumentException ex) { Console.WriteLine(ex.Message); }
        }

        Console.Write($"New department [{student.DepartmentName}]: ");
        string dept = Console.ReadLine()?.Trim() ?? "";
        if (!string.IsNullOrEmpty(dept)) student.DepartmentName = dept;

        SaveToFile();
        Console.WriteLine("Student updated and saved.");
    }

    static void DeleteStudent()
    {
        Console.Write("Enter student ID to delete: ");
        if (!int.TryParse(Console.ReadLine(), out int id)) { Console.WriteLine("Invalid ID."); return; }
        var student = _students.FirstOrDefault(s => s.Id == id);
        if (student == null) { Console.WriteLine("Student not found."); return; }

        _students.Remove(student);
        SaveToFile();
        Console.WriteLine("Student deleted and saved.");
    }

    static void ShowStatistics()
    {
        if (_students.Count == 0) { Console.WriteLine("No students."); return; }

        var departments = _students.Select(s => s.DepartmentName).Distinct().OrderBy(d => d).ToList();

        foreach (var dept in departments)
        {
            var group = _students.Where(s => s.DepartmentName == dept).ToList();
            Console.WriteLine($"\n{dept}:");
            Console.WriteLine($"  Count:        {group.Count}");
            Console.WriteLine($"  Average Age:  {group.Average(s => s.Age):F1}");
            Console.WriteLine($"  Oldest Age:   {group.Max(s => s.Age)}");
            Console.WriteLine($"  Youngest Age: {group.Min(s => s.Age)}");
        }

        var largest  = departments.OrderByDescending(d => _students.Count(s => s.DepartmentName == d)).First();
        var smallest = departments.OrderBy(d => _students.Count(s => s.DepartmentName == d)).First();

        Console.WriteLine($"\nMost students:   {largest}");
        Console.WriteLine($"Fewest students: {smallest}");
    }
}

