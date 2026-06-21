namespace StudentManagement.Core.Models;

public class Student
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public char Grade { get; set; }
    public string ExternalData { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public Student()
    {
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
        ExternalData = string.Empty;
    }
}
