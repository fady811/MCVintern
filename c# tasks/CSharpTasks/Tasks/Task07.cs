namespace CSharpTasks.Tasks;

public static class Task07
{
    public static void Run()
    {
        Console.Write("Enter first name: ");
        string firstName = Console.ReadLine()?.Trim() ?? "";

        Console.Write("Enter last name: ");
        string lastName = Console.ReadLine()?.Trim() ?? "";

        string fullName = $"{firstName} {lastName}".Trim();

        Console.WriteLine($"Full name:            {fullName}");
        Console.WriteLine($"Uppercase:            {fullName.ToUpper()}");
        Console.WriteLine($"Lowercase:            {fullName.ToLower()}");
        Console.WriteLine($"Number of characters: {fullName.Length}");

        bool containsA = fullName.IndexOf('a', StringComparison.OrdinalIgnoreCase) >= 0;
        Console.WriteLine(containsA
            ? "The name contains the letter 'a'."
            : "The name does not contain the letter 'a'.");
    }
}

