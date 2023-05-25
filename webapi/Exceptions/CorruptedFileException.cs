namespace webapi.Exceptions;

public class CorruptedFileException : Exception
{
    public CorruptedFileException() { }
    public CorruptedFileException(string message) : base(message) { }
    public CorruptedFileException(String message, Exception innerException) : base(message, innerException) { }
}