namespace CSharpTasks.Tasks;

public class StudentT15
{
    public int Id { get; set; }
    public string Name { get; set; }

    private int _age;
    public int Age
    {
        get => _age;
        set
        {
            if (value < 5)
            {
                Console.WriteLine("Error: Age cannot be less than 5.");
                return;
            }
            _age = value;
        }
    }

    private float _grade;
    public float Grade
    {
        get => _grade;
        set
        {
            if (value < 0 || value > 100)
            {
                Console.WriteLine("Error: Grade must be between 0 and 100.");
                return;
            }
            _grade = value;
        }
    }

    public string DepartmentName { get; set; }

    public StudentT15(int id, string name, int age, float grade, string departmentName)
    {
        Id = id;
        Name = name;
        Age = age;
        Grade = grade;
        DepartmentName = departmentName;
    }

    public void DisplayInfo()
    {
        Console.WriteLine($"[{Id}] {Name} | Age: {Age} | Dept: {DepartmentName} | Grade: {Grade:F2}");
    }
}

public static class Task15
{
    public static void Run()
    {
        // Valid student
        var s1 = new StudentT15(1, "Fady", 21, 85f, "CS");
        s1.DisplayInfo();

        // Invalid age
        var s2 = new StudentT15(2, "Sara", 3, 70f, "IS");

        // Invalid grade
        var s3 = new StudentT15(3, "Omar", 20, 150f, "SE");
    }
}

