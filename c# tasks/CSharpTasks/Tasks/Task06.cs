namespace CSharpTasks.Tasks;

public static class Task06
{
    public static void Run()
    {
        Console.Write("Enter your age: ");
        string input = Console.ReadLine() ?? "";

        bool isValid = int.TryParse(input, out int age) && age >= 0;

        if (!isValid)
        {
            Console.WriteLine("Invalid age entered.");
            return;
        }

        if (age <= 12)
            Console.WriteLine("Category: Child");
        else if (age <= 19)
            Console.WriteLine("Category: Teenager");
        else if (age <= 64)
            Console.WriteLine("Category: Adult");
        else
            Console.WriteLine("Category: Senior");
    }
}

