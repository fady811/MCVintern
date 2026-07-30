namespace CSharpTasks.Tasks;

public class PersonT16
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }

    public PersonT16(int id, string name, int age)
    {
        Id = id;
        Name = name;
        Age = age;
    }

    public virtual void DisplayInfo()
    {
        Console.WriteLine($"[{Id}] {Name}, Age: {Age}");
    }
}

public class StudentT16 : PersonT16
{
    public float Grade { get; set; }
    public string DepartmentName { get; set; }

    public StudentT16(int id, string name, int age, float grade, string dept)
        : base(id, name, age)
    {
        Grade = grade;
        DepartmentName = dept;
    }

    public override void DisplayInfo()
    {
        Console.WriteLine($"[Student] [{Id}] {Name}, Age: {Age}, Dept: {DepartmentName}, Grade: {Grade:F2}");
    }
}

public class TeacherT16 : PersonT16
{
    public string Subject { get; set; }

    public TeacherT16(int id, string name, int age, string subject)
        : base(id, name, age)
    {
        Subject = subject;
    }

    public override void DisplayInfo()
    {
        Console.WriteLine($"[Teacher] [{Id}] {Name}, Age: {Age}, Subject: {Subject}");
    }
}

public static class Task16
{
    public static void Run()
    {
        var student = new StudentT16(1, "Fady Botrus", 21, 92f, "Computer Science");
        var teacher = new TeacherT16(2, "Dr. Ahmed Ali", 45, "Data Structures");

        student.DisplayInfo();
        teacher.DisplayInfo();
    }
}

