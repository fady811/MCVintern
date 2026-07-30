namespace CSharpTasks.Tasks;

public enum StudentStatus
{
    Active,
    Graduated,
    Suspended
}

public class StudentT19
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }
    public float Grade { get; set; }
    public string DepartmentName { get; set; }
    public StudentStatus Status { get; set; }

    public StudentT19(int id, string name, int age, float grade, string dept, StudentStatus status)
    {
        Id = id;
        Name = name;
        Age = age;
        Grade = grade;
        DepartmentName = dept;
        Status = status;
    }

    public void DisplayInfo()
    {
        Console.WriteLine($"[{Id}] {Name} | Age: {Age} | Dept: {DepartmentName} | Grade: {Grade:F2} | Status: {Status}");
    }
}

public static class Task19
{
    public static void Run()
    {
        Console.Write("Enter student name: ");
        string name = Console.ReadLine()?.Trim() ?? "";

        Console.WriteLine("Select status:");
        Console.WriteLine("  1. Active");
        Console.WriteLine("  2. Graduated");
        Console.WriteLine("  3. Suspended");
        Console.Write("Choice: ");
        string choice = Console.ReadLine() ?? "";

        StudentStatus status = choice switch
        {
            "2" => StudentStatus.Graduated,
            "3" => StudentStatus.Suspended,
            _ => StudentStatus.Active
        };

        var student = new StudentT19(1, name, 20, 85f, "Computer Science", status);
        student.DisplayInfo();
    }
}

