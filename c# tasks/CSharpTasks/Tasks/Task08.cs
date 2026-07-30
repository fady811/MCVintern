namespace CSharpTasks.Tasks;

public static class Task08
{
    public static void Run()
    {
        int[] numbers = new int[5];

        for (int i = 0; i < 5; i++)
        {
            Console.Write($"Enter number {i + 1}: ");
            numbers[i] = Convert.ToInt32(Console.ReadLine());
        }

        Console.WriteLine($"Total:   {numbers.Sum()}");
        Console.WriteLine($"Average: {numbers.Average():F2}");
        Console.WriteLine($"Maximum: {numbers.Max()}");
        Console.WriteLine($"Minimum: {numbers.Min()}");
    }
}

