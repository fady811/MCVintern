namespace CSharpTasks.Tasks;

public static class Task11
{
    public static void Run()
    {
        int age = ReadInt("Enter student age: ");
        float grade = ReadFloat("Enter student grade (0-100): ");
        Console.Write("Enter student name: ");
        string name = Console.ReadLine()?.Trim() ?? "";
        Console.Write("Enter department: ");
        string dept = Console.ReadLine()?.Trim() ?? "";

        string result = CalculateGradeResult(grade);
        PrintStudentInfo(name, age, dept, grade, result);
    }

    public static int ReadInt(string prompt)
    {
        Console.Write(prompt);
        return Convert.ToInt32(Console.ReadLine());
    }

    public static float ReadFloat(string prompt)
    {
        Console.Write(prompt);
        return Convert.ToSingle(Console.ReadLine());
    }

    public static string CalculateGradeResult(float grade)
    {
        if (grade >= 90) return "Excellent";
        if (grade >= 80) return "Very Good";
        if (grade >= 70) return "Good";
        if (grade >= 60) return "Pass";
        return "Fail";
    }

    public static void PrintStudentInfo(string name, int age, string dept, float grade, string result)
    {
        Console.WriteLine("\n--- Student Info ---");
        Console.WriteLine($"Name:       {name}");
        Console.WriteLine($"Age:        {age}");
        Console.WriteLine($"Department: {dept}");
        Console.WriteLine($"Grade:      {grade:F2} ({result})");
    }
}

