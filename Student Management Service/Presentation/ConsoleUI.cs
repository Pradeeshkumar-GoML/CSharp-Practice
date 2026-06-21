using StudentManagement.Core.Interfaces;

namespace StudentManagement.Presentation;

public class ConsoleUI
{
    private readonly IStudentService _studentService;
    private readonly IAnalyticsService _analyticsService;
    private readonly ILogger _logger;

    public ConsoleUI(IStudentService studentService, IAnalyticsService analyticsService, ILogger logger)
    {
        _studentService = studentService;
        _analyticsService = analyticsService;
        _logger = logger;
    }

    public async Task RunAsync()
    {
        Console.Clear();
        Console.WriteLine(new string('=', 60));
        Console.WriteLine("   STUDENT MANAGEMENT SYSTEM");
        Console.WriteLine(new string('=', 60));

        bool running = true;
        while (running)
        {
            Console.WriteLine("\n1. View All Students");
            Console.WriteLine("2. Add New Student");
            Console.WriteLine("3. Update Student");
            Console.WriteLine("4. Delete Student");
            Console.WriteLine("5. Search Student");
            Console.WriteLine("6. View Analytics");
            Console.WriteLine("7. Enrich Students with External Data");
            Console.WriteLine("8. Exit");
            Console.Write("\nSelect option: ");

            var choice = Console.ReadLine() ?? "";

            try
            {
                switch (choice)
                {
                    case "1": await ViewAllStudents(); break;
                    case "2": await AddStudent(); break;
                    case "3": await UpdateStudent(); break;
                    case "4": await DeleteStudent(); break;
                    case "5": await SearchStudent(); break;
                    case "6": await ViewAnalytics(); break;
                    case "7": await EnrichStudents(); break;
                    case "8": running = false; break;
                    default: Console.WriteLine("Invalid option"); break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                _logger.Error(ex.Message, ex);
            }

            if (running && choice != "7")
            {
                Console.Write("\nPress any key to continue...");
                Console.ReadKey();
                Console.Clear();
            }
        }

        Console.WriteLine("\nThank you for using Student Management System!");
    }

    private async Task ViewAllStudents()
    {
        Console.Clear();
        var students = await _studentService.GetAllStudentsAsync();

        if (students.Count == 0)
        {
            Console.WriteLine("No students found.");
            return;
        }

        Console.WriteLine(new string('=', 90));
        Console.WriteLine($"{"ID",-5} {"Name",-20} {"Grade",-7} {"Created",-25} {"External Data",-30}");
        Console.WriteLine(new string('=', 90));

        foreach (var s in students)
        {
            var data = string.IsNullOrEmpty(s.ExternalData) ? "Not available" :
                (s.ExternalData.Length > 25 ? s.ExternalData.Substring(0, 25) + "..." : s.ExternalData);
            Console.WriteLine($"{s.Id,-5} {s.Name,-20} {s.Grade,-7} {s.CreatedAt:yyyy-MM-dd HH:mm:ss,-25} {data,-30}");
        }
    }

    private async Task AddStudent()
    {
        Console.Clear();
        Console.Write("Enter name: ");
        var name = Console.ReadLine() ?? "";
        Console.Write("Enter grade (A/B/C/D/F): ");
        if (char.TryParse(Console.ReadLine()?.ToUpper(), out char grade) && "ABCDF".Contains(grade))
        {
            await _studentService.AddStudentAsync(name, grade);
            Console.WriteLine("Student added successfully!");
        }
        else
        {
            Console.WriteLine("Invalid grade.");
        }
    }

    private async Task UpdateStudent()
    {
        Console.Clear();
        Console.Write("Enter student ID: ");
        if (int.TryParse(Console.ReadLine(), out int id))
        {
            var student = await _studentService.GetStudentByIdAsync(id);
            Console.WriteLine($"Current: {student.Name} (Grade: {student.Grade})");
            Console.Write("New name (Enter to skip): ");
            var newName = Console.ReadLine();
            Console.Write("New grade (Enter to skip): ");
            var newGrade = Console.ReadLine();

            var name = string.IsNullOrWhiteSpace(newName) ? student.Name : newName;
            var grade = (char.TryParse(newGrade?.ToUpper(), out char g) && "ABCDF".Contains(g)) ? g : student.Grade;

            await _studentService.UpdateStudentAsync(id, name, grade);
            Console.WriteLine("Student updated!");
        }
    }

    private async Task DeleteStudent()
    {
        Console.Clear();
        Console.Write("Enter student ID: ");
        if (int.TryParse(Console.ReadLine(), out int id))
        {
            var student = await _studentService.GetStudentByIdAsync(id);
            Console.Write($"Delete {student.Name}? (yes/no): ");
            if (Console.ReadLine()?.ToLower() == "yes")
            {
                await _studentService.DeleteStudentAsync(id);
                Console.WriteLine("Deleted!");
            }
        }
    }

    private async Task SearchStudent()
    {
        Console.Clear();
        Console.WriteLine("1. Search by Name");
        Console.WriteLine("2. Search by Grade");
        Console.Write("Choose: ");
        var choice = Console.ReadLine();

        if (choice == "1")
        {
            Console.Write("Enter name: ");
            var results = await _studentService.SearchStudentsAsync(Console.ReadLine() ?? "");
            if (results.Count == 0)
                Console.WriteLine("No results.");
            else
                foreach (var r in results)
                    Console.WriteLine($"  {r.Id}. {r.Name} - Grade {r.Grade}");
        }
        else if (choice == "2")
        {
            Console.Write("Enter grade: ");
            if (char.TryParse(Console.ReadLine()?.ToUpper(), out char grade))
            {
                var results = await _studentService.GetStudentsByGradeAsync(grade);
                if (results.Count == 0)
                    Console.WriteLine("No results.");
                else
                    foreach (var r in results)
                        Console.WriteLine($"  {r.Id}. {r.Name}");
            }
        }
    }

    private async Task ViewAnalytics()
    {
        Console.Clear();
        await _analyticsService.ShowStudentAnalyticsAsync();
    }

    private async Task EnrichStudents()
    {
        Console.Clear();
        Console.WriteLine("Enriching students with external data...\n");
        var startTime = DateTime.UtcNow;
        await _studentService.EnrichStudentsAsync();
        var elapsed = (DateTime.UtcNow - startTime).TotalSeconds;
        Console.WriteLine($"\nCompleted in {elapsed:F2} seconds!");
    }
}
