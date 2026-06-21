namespace StudentManagement.Core.Exceptions;

public class InvalidGradeException : Exception
{
    public InvalidGradeException(string message) : base(message) { }
}

public class StudentNotFoundException : Exception
{
    public StudentNotFoundException(string message) : base(message) { }
}

public class DuplicateStudentException : Exception
{
    public DuplicateStudentException(string message) : base(message) { }
}
