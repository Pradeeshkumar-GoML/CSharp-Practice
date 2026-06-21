namespace StudentManagement.Core.Interfaces;

using StudentManagement.Core.Models;

public interface IStudentRepository
{
    Task<List<Student>> GetAllAsync();
    Task<Student> GetByIdAsync(int id);
    Task<List<Student>> SearchByNameAsync(string name);
    Task<List<Student>> GetByGradeAsync(char grade);
    Task AddAsync(Student student);
    Task UpdateAsync(Student student);
    Task DeleteAsync(int id);
    Task SaveAsync();
}

public interface IApiClient
{
    Task<string> FetchQuoteAsync(CancellationToken cancellationToken = default);
}

public interface IStudentService
{
    Task<List<Student>> GetAllStudentsAsync();
    Task<Student> GetStudentByIdAsync(int id);
    Task<List<Student>> SearchStudentsAsync(string name);
    Task<List<Student>> GetStudentsByGradeAsync(char grade);
    Task AddStudentAsync(string name, char grade);
    Task UpdateStudentAsync(int id, string name, char grade);
    Task DeleteStudentAsync(int id);
    Task EnrichStudentsAsync();
}

public interface IAnalyticsService
{
    Task ShowStudentAnalyticsAsync();
}

public interface ILogger
{
    void Info(string message);
    void Error(string message, Exception ex);
    void Warning(string message);
}
