namespace webapi.Exceptions;

public class DuplicateModuleException : Exception
{
    public DuplicateModuleException() { }
    public DuplicateModuleException(string message) : base(message) { }
    public DuplicateModuleException(String message, Exception innerException) : base(message, innerException) { }
}