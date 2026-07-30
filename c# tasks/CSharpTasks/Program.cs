using CSharpTasks.Tasks;

while (true)
{
    Console.WriteLine("\n=============================");
    Console.WriteLine("   C# Tasks - Select a Task");
    Console.WriteLine("=============================");
    Console.WriteLine(" 1  - First Console Program");
    Console.WriteLine(" 2  - Student Info Input");
    Console.WriteLine(" 3  - Simple Calculator");
    Console.WriteLine(" 4  - Calculator Menu");
    Console.WriteLine(" 5  - Grade Result");
    Console.WriteLine(" 6  - Age Category");
    Console.WriteLine(" 7  - Names and Strings");
    Console.WriteLine(" 8  - Numbers Practice");
    Console.WriteLine(" 9  - Loop Practice");
    Console.WriteLine("10  - Student List");
    Console.WriteLine("11  - Methods");
    Console.WriteLine("12  - Method Overloading");
    Console.WriteLine("13  - Student Class");
    Console.WriteLine("14  - Department Class");
    Console.WriteLine("15  - Access Modifiers & Validation");
    Console.WriteLine("16  - Inheritance");
    Console.WriteLine("17  - Polymorphism");
    Console.WriteLine("18  - Abstraction & Interface");
    Console.WriteLine("19  - Enum");
    Console.WriteLine("20  - Student Menu (basic)");
    Console.WriteLine("21  - Student CRUD");
    Console.WriteLine("22  - Department Statistics");
    Console.WriteLine("23  - File Database (full app)");
    Console.WriteLine("24  - Final Application");
    Console.WriteLine(" 0  - Exit");
    Console.Write("\nEnter task number: ");

    string input = Console.ReadLine()?.Trim() ?? "";
    Console.WriteLine();

    switch (input)
    {
        case "1":  Task01.Run(); break;
        case "2":  Task02.Run(); break;
        case "3":  Task03.Run(); break;
        case "4":  Task04.Run(); break;
        case "5":  Task05.Run(); break;
        case "6":  Task06.Run(); break;
        case "7":  Task07.Run(); break;
        case "8":  Task08.Run(); break;
        case "9":  Task09.Run(); break;
        case "10": Task10.Run(); break;
        case "11": Task11.Run(); break;
        case "12": Task12.Run(); break;
        case "13": Task13.Run(); break;
        case "14": Task14.Run(); break;
        case "15": Task15.Run(); break;
        case "16": Task16.Run(); break;
        case "17": Task17.Run(); break;
        case "18": Task18.Run(); break;
        case "19": Task19.Run(); break;
        case "20": Task20.Run(); break;
        case "21": Task21.Run(); break;
        case "22": Task22.Run(); break;
        case "23": Task23.Run(); break;
        case "24": Task24.Run(); break;
        case "0":  Console.WriteLine("Goodbye!"); return;
        default:   Console.WriteLine("Invalid option."); break;
    }
}

