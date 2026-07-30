namespace CSharpTasks.Tasks;

// Reuses PersonT16, StudentT16, TeacherT16 from Task16 via polymorphism demo
public static class Task17
{
    public static void Run()
    {
        var people = new List<PersonT16>
        {
            new StudentT16(1, "Fady Botrus", 21, 92f, "Computer Science"),
            new TeacherT16(2, "Dr. Ahmed Ali", 45, "Data Structures"),
            new StudentT16(3, "Sara Hassan", 20, 78f, "Information Systems"),
            new TeacherT16(4, "Dr. Mona Samir", 38, "Algorithms")
        };

        Console.WriteLine("All People (Polymorphic call):");
        foreach (var person in people)
        {
            person.DisplayInfo();
        }
    }
}

