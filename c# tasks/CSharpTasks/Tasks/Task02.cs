namespace CSharpTasks.Tasks;

public static class Task02
{
    public static void Run()
    {
        Console.Write("Enter student name: ");
        string name = Console.ReadLine()?.Trim() ?? "";

        Console.Write("Enter student age: ");
        int age = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter department: ");
        string department = Console.ReadLine()?.Trim() ?? "";

        Console.Write("Enter grade (0-100): ");
        float grade = Convert.ToSingle(Console.ReadLine());

        Console.WriteLine($"\n--- Student Info ---");
        Console.WriteLine($"Name:       {name}");
        Console.WriteLine($"Age:        {age}");
        Console.WriteLine($"Department: {department}");
        Console.WriteLine($"Grade:      {grade:F2}");
    }
}

