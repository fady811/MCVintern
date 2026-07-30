namespace CSharpTasks.Tasks;

public static class Task12
{
    public static void Run()
    {
        PrintStudent("Alice");
        PrintStudent("Bob", 20);
        PrintStudent("Carol", 22, "Computer Science");
    }

    // Overload 1: name only
    static void PrintStudent(string name)
    {
        Console.WriteLine($"Student: {name}");
    }

    // Overload 2: name and age
    static void PrintStudent(string name, int age)
    {
        Console.WriteLine($"Student: {name}, Age: {age}");
    }

    // Overload 3: name, age, and department
    static void PrintStudent(string name, int age, string department)
    {
        Console.WriteLine($"Student: {name}, Age: {age}, Department: {department}");
    }
}

