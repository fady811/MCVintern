namespace CSharpTasks.Models;

public enum Status { Active, Graduated, Suspended }

public class Student
{
    public int Id { get; set; }
    public string Name { get; set; }

    private int _age;
    public int Age
    {
        get => _age;
        set
        {
            if (value < 5) throw new ArgumentException("Age cannot be less than 5.");
            _age = value;
        }
    }

    private float _grade;
    public float Grade
    {
        get => _grade;
        set
        {
            if (value < 0 || value > 100) throw new ArgumentException("Grade must be 0-100.");
            _grade = value;
        }
    }

    public string DepartmentName { get; set; }
    public Status Status { get; set; }

    public Student(int id, string name, int age, float grade, string departmentName, Status status = Status.Active)
    {
        Id = id;
        Name = name;
        Age = age;
        Grade = grade;
        DepartmentName = departmentName;
        Status = status;
    }

    public string GradeResult()
    {
        if (Grade >= 90) return "Excellent";
        if (Grade >= 80) return "Very Good";
        if (Grade >= 70) return "Good";
        if (Grade >= 60) return "Pass";
        return "Fail";
    }

    public void DisplayInfo()
    {
        Console.WriteLine($"[{Id}] {Name} | Age: {Age} | Dept: {DepartmentName} | Grade: {Grade:F2} ({GradeResult()}) | Status: {Status}");
    }

    // Serialize to file line
    public string ToFileLine() =>
        $"{Id}|{Name}|{Age}|{Grade}|{DepartmentName}|{Status}";

    // Deserialize from file line
    public static Student? FromFileLine(string line)
    {
        var parts = line.Split('|');
        if (parts.Length != 6) return null;
        return new Student(
            int.Parse(parts[0]),
            parts[1],
            int.Parse(parts[2]),
            float.Parse(parts[3]),
            parts[4],
            Enum.Parse<Status>(parts[5])
        );
    }
}

