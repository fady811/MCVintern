namespace CSharpTasks.Tasks;

public static class Task09
{
    public static void Run()
    {
        // for loop: print 1-20, skip multiples of 3, stop at 17
        Console.WriteLine("--- for loop ---");
        for (int i = 1; i <= 20; i++)
        {
            if (i % 3 == 0) continue;
            if (i == 17) break;
            Console.Write($"{i} ");
        }

        // while loop: print even numbers from 2 to 20
        Console.WriteLine("\n--- while loop (even numbers 2-20) ---");
        int n = 2;
        while (n <= 20)
        {
            Console.Write($"{n} ");
            n += 2;
        }
        Console.WriteLine();
    }
}

