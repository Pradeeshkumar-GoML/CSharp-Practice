namespace StudentManagement.Core.Services;

using StudentManagement.Core.Models;
using StudentManagement.Core.Interfaces;
using StudentManagement.Core.Exceptions;

public class StudentService : IStudentService
{
    private readonly IStudentRepository _repository;
    private readonly IApiClient _apiClient;
    private readonly ILogger _logger;
    private readonly char[] _validGrades = { 'A', 'B', 'C', 'D', 'F' };

    public StudentService(IStudentRepository repository, IApiClient apiClient, ILogger logger)
    {
        _repository = repository;
        _apiClient = apiClient;
        _logger = logger;
    }

    private void ValidateGrade(char grade)
    {
        if (!_validGrades.Contains(grade))
            throw new InvalidGradeException($"Grade must be one of: {string.Join(", ", _validGrades)}");
    }

    private void ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Length < 2)
            throw new ArgumentException("Name must be at least 2 characters long");
    }

    public async Task<List<Student>> GetAllStudentsAsync()
    {
        try
        {
            var students = await _repository.GetAllAsync();
            _logger.Info($"Retrieved {students.Count} students");
            return students;
        }
        catch (Exception ex)
        {
            _logger.Error("Failed to retrieve students", ex);
            throw;
        }
    }

    public async Task<Student> GetStudentByIdAsync(int id)
    {
        try
        {
            var student = await _repository.GetByIdAsync(id);
            if (student == null)
                throw new StudentNotFoundException($"Student with ID {id} not found");
            return student;
        }
        catch (Exception ex)
        {
            _logger.Error($"Failed to retrieve student {id}", ex);
            throw;
        }
    }

    public async Task<List<Student>> SearchStudentsAsync(string name)
    {
        try
        {
            var students = await _repository.SearchByNameAsync(name);
            _logger.Info($"Found {students.Count} students matching: {name}");
            return students;
        }
        catch (Exception ex)
        {
            _logger.Error($"Search failed for: {name}", ex);
            throw;
        }
    }

    public async Task<List<Student>> GetStudentsByGradeAsync(char grade)
    {
        try
        {
            ValidateGrade(grade);
            var students = await _repository.GetByGradeAsync(grade);
            _logger.Info($"Found {students.Count} students with grade {grade}");
            return students;
        }
        catch (Exception ex)
        {
            _logger.Error($"Failed to get students by grade {grade}", ex);
            throw;
        }
    }

    public async Task AddStudentAsync(string name, char grade)
    {
        try
        {
            ValidateName(name);
            ValidateGrade(grade);

            var student = new Student { Name = name, Grade = grade };
            await _repository.AddAsync(student);
            await _repository.SaveAsync();
            _logger.Info($"Student added: {name} (Grade: {grade})");
        }
        catch (Exception ex)
        {
            _logger.Error($"Failed to add student: {name}", ex);
            throw;
        }
    }

    public async Task UpdateStudentAsync(int id, string name, char grade)
    {
        try
        {
            ValidateName(name);
            ValidateGrade(grade);

            var student = await GetStudentByIdAsync(id);
            student.Name = name;
            student.Grade = grade;
            student.UpdatedAt = DateTime.UtcNow;

            await _repository.UpdateAsync(student);
            await _repository.SaveAsync();
            _logger.Info($"Student updated: ID {id}");
        }
        catch (Exception ex)
        {
            _logger.Error($"Failed to update student {id}", ex);
            throw;
        }
    }

    public async Task DeleteStudentAsync(int id)
    {
        try
        {
            var student = await GetStudentByIdAsync(id);
            await _repository.DeleteAsync(id);
            await _repository.SaveAsync();
            _logger.Info($"Student deleted: {student.Name} (ID: {id})");
        }
        catch (Exception ex)
        {
            _logger.Error($"Failed to delete student {id}", ex);
            throw;
        }
    }

    public async Task EnrichStudentsAsync()
    {
        try
        {
            var students = await _repository.GetAllAsync();
            if (students.Count == 0)
            {
                _logger.Info("No students to enrich");
                return;
            }

            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(30));
            var tasks = students.Select(s => EnrichStudentDataAsync(s, cts.Token)).ToList();

            await Task.WhenAll(tasks);
            await _repository.SaveAsync();
            _logger.Info("Enrichment completed");
        }
        catch (OperationCanceledException)
        {
            _logger.Warning("Enrichment operation timed out");
        }
        catch (Exception ex)
        {
            _logger.Error("Enrichment failed", ex);
            throw;
        }
    }

    private async Task EnrichStudentDataAsync(Student student, CancellationToken cancellationToken)
    {
        try
        {
            var startTime = DateTime.UtcNow;
            string? data = null;
            int attempts = 0;

            while (attempts < 3 && data == null)
            {
                try
                {
                    data = await _apiClient.FetchQuoteAsync(cancellationToken);
                    break;
                }
                catch
                {
                    attempts++;
                    if (attempts < 3)
                        await Task.Delay(1000 * attempts, cancellationToken);
                }
            }

            if (data != null)
            {
                student.ExternalData = data;
                await _repository.UpdateAsync(student);
                var elapsed = (DateTime.UtcNow - startTime).TotalMilliseconds;
                _logger.Info($"Student {student.Id} enriched in {elapsed:F0}ms");
            }
        }
        catch (OperationCanceledException)
        {
            _logger.Warning($"Enrichment cancelled for student {student.Id}");
        }
        catch (Exception ex)
        {
            _logger.Error($"Error enriching student {student.Id}", ex);
        }
    }
}

public class AnalyticsService : IAnalyticsService
{
    private readonly IStudentRepository _studentRepository;
    private readonly ILogger _logger;

    public AnalyticsService(IStudentRepository studentRepository, ILogger logger)
    {
        _studentRepository = studentRepository;
        _logger = logger;
    }

    public async Task ShowStudentAnalyticsAsync()
    {
        try
        {
            var students = await _studentRepository.GetAllAsync();

            if (students.Count == 0)
            {
                Console.WriteLine("\nNo students for analytics.");
                return;
            }

            Console.WriteLine("\n" + new string('=', 60));
            Console.WriteLine("STUDENT ANALYTICS");
            Console.WriteLine(new string('=', 60));

            var gradeMap = new Dictionary<char, int> { { 'A', 4 }, { 'B', 3 }, { 'C', 2 }, { 'D', 1 }, { 'F', 0 } };
            var avgGrade = students.Average(s => gradeMap[s.Grade]);

            Console.WriteLine($"\nTotal Students: {students.Count}");
            Console.WriteLine($"Average Grade (numerical): {avgGrade:F2}");

            var byGrade = students.GroupBy(s => s.Grade).OrderByDescending(g => g.Key);
            Console.WriteLine("\nStudents by Grade:");
            foreach (var group in byGrade)
                Console.WriteLine($"  Grade {group.Key}: {group.Count()} student(s)");

            var sortedByName = students.OrderBy(s => s.Name);
            Console.WriteLine("\nStudents Sorted by Name:");
            foreach (var student in sortedByName)
                Console.WriteLine($"  {student.Id}. {student.Name} - Grade {student.Grade}");

            _logger.Info("Student analytics displayed");
        }
        catch (Exception ex)
        {
            _logger.Error("Failed to show student analytics", ex);
            throw;
        }
    }
}
