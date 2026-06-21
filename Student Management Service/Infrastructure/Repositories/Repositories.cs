using System.Text.Json;
using StudentManagement.Core.Models;
using StudentManagement.Core.Interfaces;
using StudentManagement.Core.Exceptions;

namespace StudentManagement.Infrastructure.Repositories;

public class StudentRepository : IStudentRepository
{
    private List<Student> _students;
    private readonly string _filePath;
    private readonly ILogger _logger;
    private int _nextId;

    public StudentRepository(string filePath, ILogger logger)
    {
        _filePath = filePath;
        _logger = logger;
        _students = new List<Student>();
        _nextId = 1;
        Load();
    }

    private void Load()
    {
        try
        {
            if (File.Exists(_filePath))
            {
                var json = File.ReadAllText(_filePath);
                _students = JsonSerializer.Deserialize<List<Student>>(json) ?? new List<Student>();
                if (_students.Count > 0)
                    _nextId = _students.Max(s => s.Id) + 1;
                _logger.Info($"Loaded {_students.Count} students");
            }
            else
            {
                _students = new List<Student>();
            }
        }
        catch (Exception ex)
        {
            _logger.Error("Failed to load students", ex);
            _students = new List<Student>();
        }
    }

    public Task<List<Student>> GetAllAsync() => Task.FromResult(new List<Student>(_students));

    public Task<Student> GetByIdAsync(int id) => Task.FromResult(_students.FirstOrDefault(s => s.Id == id) ?? throw new StudentNotFoundException($"Student {id} not found"));

    public Task<List<Student>> SearchByNameAsync(string name) =>
        Task.FromResult(_students.Where(s => s.Name.Contains(name, StringComparison.OrdinalIgnoreCase)).ToList());

    public Task<List<Student>> GetByGradeAsync(char grade) =>
        Task.FromResult(_students.Where(s => s.Grade == grade).ToList());

    public Task AddAsync(Student student)
    {
        if (_students.Any(s => s.Name.Equals(student.Name, StringComparison.OrdinalIgnoreCase)))
            throw new DuplicateStudentException($"Student '{student.Name}' already exists");

        student.Id = _nextId++;
        _students.Add(student);
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Student student)
    {
        var existing = _students.FirstOrDefault(s => s.Id == student.Id);
        if (existing == null)
            throw new StudentNotFoundException($"Student {student.Id} not found");

        existing.Name = student.Name;
        existing.Grade = student.Grade;
        existing.ExternalData = student.ExternalData;
        existing.UpdatedAt = DateTime.UtcNow;
        return Task.CompletedTask;
    }

    public Task DeleteAsync(int id)
    {
        var student = _students.FirstOrDefault(s => s.Id == id);
        if (student == null)
            throw new StudentNotFoundException($"Student {id} not found");
        _students.Remove(student);
        return Task.CompletedTask;
    }

    public async Task SaveAsync()
    {
        try
        {
            var directory = Path.GetDirectoryName(_filePath);
            if (!string.IsNullOrEmpty(directory))
            {
                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }
            }

            var options = new JsonSerializerOptions { WriteIndented = true };
            var json = JsonSerializer.Serialize(_students, options);
            await File.WriteAllTextAsync(_filePath, json);
            _logger.Info($"Saved {_students.Count} students to {_filePath}");
        }
        catch (Exception ex)
        {
            _logger.Error($"Failed to save students to {_filePath}", ex);
            throw;
        }
    }
}
