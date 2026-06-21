namespace ProductManagement.Core.Exceptions;

public class InvalidPriceException : Exception
{
    public InvalidPriceException(string message) : base(message) { }
}

public class ProductNotFoundException : Exception
{
    public ProductNotFoundException(string message) : base(message) { }
}

public class DuplicateProductException : Exception
{
    public DuplicateProductException(string message) : base(message) { }
}
