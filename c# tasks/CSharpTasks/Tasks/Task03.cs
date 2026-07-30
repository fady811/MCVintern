namespace CSharpTasks.Tasks;

public static class Task03
{
    public static void Run()
    {
        Console.Write("Enter first number: ");
        float num1 = Convert.ToSingle(Console.ReadLine());

        Console.Write("Enter second number: ");
        float num2 = Convert.ToSingle(Console.ReadLine());

        Console.WriteLine($"Addition:       {num1 + num2}");
        Console.WriteLine($"Subtraction:    {num1 - num2}");
        Console.WriteLine($"Multiplication: {num1 * num2}");

        if (num2 == 0)
            Console.WriteLine("Division:       Cannot divide by zero.");
        else
            Console.WriteLine($"Division:       {num1 / num2}");

        Console.WriteLine($"Modulus:        {num1 % num2}");
    }
}

