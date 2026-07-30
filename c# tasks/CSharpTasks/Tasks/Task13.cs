namespace CSharpTasks.Tasks;

public class StudentT13
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }
    public float Grade { get; set; }
    public string DepartmentName { get; set; }

    public StudentT13(int id, string name, int age, float grade, string departmentName)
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

public static class Task13
{
    public static void Run()
    {
        var s1 = new StudentT13(1, "Fady Botrus", 21, 92.5f, "Computer Science");
        var s2 = new StudentT13(2, "Sara Ahmed", 20, 78.0f, "Information Systems");

        s1.DisplayInfo();
        s2.DisplayInfo();
    }
}

