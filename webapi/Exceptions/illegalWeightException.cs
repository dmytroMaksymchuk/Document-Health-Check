namespace webapi.Exceptions;

public class IllegalWeightException : Exception
{
    public IllegalWeightException() { }
    public IllegalWeightException(string message) : base(message) { }
    public IllegalWeightException(String message, Exception innerException) : base(message, innerException) { }
}