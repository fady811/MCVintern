using CSharpTasks.Models;

namespace CSharpTasks.Tasks;

public static class Task20
{
    private static List<Student> _students = new();
    private static int _nextId = 1;

    public static void Run()
    {
        while (true)
        {
            Console.WriteLine("\n=== Student Menu ===");
            Console.WriteLine("1. Add Student");
            Console.WriteLine("2. Show All Students");
            Console.WriteLine("3. Search Student");
            Console.WriteLine("4. Edit Student");
            Console.WriteLine("5. Delete Student");
            Console.WriteLine("6. Exit");
            Console.Write("Select: ");

            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1": AddStudent(); break;
                case "2": ShowAll(); break;
                case "3": SearchStudent(); break;
                case "4": EditStudent(); break;
                case "5": DeleteStudent(); break;
                case "6": return;
                default: Console.WriteLine("Invalid option."); break;
            }
        }
    }

    static void AddStudent()
    {
        Console.Write("Name: ");
        string name = Console.ReadLine()?.Trim() ?? "";

        Console.Write("Age: ");
        int age = Convert.ToInt32(Console.ReadLine());

        Console.Write("Grade (0-100): ");
        float grade = Convert.ToSingle(Console.ReadLine());

        Console.Write("Department: ");
        string dept = Console.ReadLine()?.Trim() ?? "";

        _students.Add(new Student(_nextId++, name, age, grade, dept));
        Console.WriteLine("Student added.");
    }

    static void ShowAll()
    {
        if (_students.Count == 0) { Console.WriteLine("No students."); return; }
        foreach (var s in _students) s.DisplayInfo();
    }

    static void SearchStudent()
    {
        Console.Write("Enter name or department to search: ");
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
        int id = Convert.ToInt32(Console.ReadLine());
        var student = _students.FirstOrDefault(s => s.Id == id);

        if (student == null) { Console.WriteLine("Student not found."); return; }

        Console.Write($"New name [{student.Name}]: ");
        string name = Console.ReadLine()?.Trim() ?? "";
        if (!string.IsNullOrEmpty(name)) student.Name = name;

        Console.Write($"New age [{student.Age}]: ");
        string ageInput = Console.ReadLine()?.Trim() ?? "";
        if (!string.IsNullOrEmpty(ageInput)) student.Age = Convert.ToInt32(ageInput);

        Console.Write($"New grade [{student.Grade}]: ");
        string gradeInput = Console.ReadLine()?.Trim() ?? "";
        if (!string.IsNullOrEmpty(gradeInput)) student.Grade = Convert.ToSingle(gradeInput);

        Console.Write($"New department [{student.DepartmentName}]: ");
        string dept = Console.ReadLine()?.Trim() ?? "";
        if (!string.IsNullOrEmpty(dept)) student.DepartmentName = dept;

        Console.WriteLine("Student updated.");
    }

    static void DeleteStudent()
    {
        Console.Write("Enter student ID to delete: ");
        int id = Convert.ToInt32(Console.ReadLine());
        var student = _students.FirstOrDefault(s => s.Id == id);

        if (student == null) { Console.WriteLine("Student not found."); return; }

        _students.Remove(student);
        Console.WriteLine("Student deleted.");
    }
}

