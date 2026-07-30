namespace CSharpTasks.Tasks;

public static class Task04
{
    public static void Run()
    {
        while (true)
        {
            Console.WriteLine("\n=== Calculator Menu ===");
            Console.WriteLine("1. Add");
            Console.WriteLine("2. Subtract");
            Console.WriteLine("3. Multiply");
            Console.WriteLine("4. Divide");
            Console.WriteLine("5. Modulus");
            Console.WriteLine("6. Exit");
            Console.Write("Select operation: ");

            string choice = Console.ReadLine() ?? "";

            if (choice == "6")
            {
                Console.WriteLine("Goodbye!");
                break;
            }

            Console.Write("Enter first number: ");
            float a = Convert.ToSingle(Console.ReadLine());

            Console.Write("Enter second number: ");
            float b = Convert.ToSingle(Console.ReadLine());

            switch (choice)
            {
                case "1":
                    Console.WriteLine($"Result: {a + b}");
                    break;
                case "2":
                    Console.WriteLine($"Result: {a - b}");
                    break;
                case "3":
                    Console.WriteLine($"Result: {a * b}");
                    break;
                case "4":
                    if (b == 0)
                        Console.WriteLine("Cannot divide by zero.");
                    else
                        Console.WriteLine($"Result: {a / b}");
                    break;
                case "5":
                    Console.WriteLine($"Result: {a % b}");
                    break;
                default:
                    Console.WriteLine("Invalid option. Please select 1-6.");
                    break;
            }
        }
    }
}

