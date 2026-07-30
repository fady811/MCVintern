namespace CSharpTasks.Tasks;

public static class Task10
{
    public static void Run()
    {
        string[] names = new string[5];
        int[] ages = new int[5];

        for (int i = 0; i < 5; i++)
        {
            Console.Write($"Enter student {i + 1} name: ");
            names[i] = Console.ReadLine()?.Trim() ?? "";

            Console.Write($"Enter student {i + 1} age: ");
            ages[i] = Convert.ToInt32(Console.ReadLine());
        }

        Console.WriteLine("\nStudents aged 18-22:");
        for (int i = 0; i < 5; i++)
        {
            if (ages[i] >= 18 && ages[i] <= 22)
                Console.WriteLine($"  {names[i]} - Age: {ages[i]}");
        }

        Console.WriteLine($"\nOldest age:  {ages.Max()}");
        Console.WriteLine($"Youngest age: {ages.Min()}");
    }
}

