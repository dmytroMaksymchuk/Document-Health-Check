namespace webapi.Exceptions;

public class IncorrectWeightTotalException : Exception
{
    public IncorrectWeightTotalException() { }
    public IncorrectWeightTotalException(string message) : base(message) { }
    public IncorrectWeightTotalException(String message, Exception innerException) : base(message, innerException) { }
}