namespace CSharpTasks.Tasks;

public static class Task05
{
    public static void Run()
    {
        Console.Write("Enter your grade (0-100): ");
        string input = Console.ReadLine() ?? "";

        if (!float.TryParse(input, out float grade))
        {
            Console.WriteLine("Invalid input. Please enter a number.");
            return;
        }

        if (grade < 0 || grade > 100)
        {
            Console.WriteLine("Error: Grade must be between 0 and 100.");
            return;
        }

        if (grade >= 90)
            Console.WriteLine("Excellent");
        else if (grade >= 80)
            Console.WriteLine("Very Good");
        else if (grade >= 70)
            Console.WriteLine("Good");
        else if (grade >= 60)
            Console.WriteLine("Pass");
        else
            Console.WriteLine("Fail");
    }
}

