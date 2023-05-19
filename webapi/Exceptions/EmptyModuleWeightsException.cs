namespace webapi.Exceptions;

public class EmptyModuleWeightsException : Exception
{
    public EmptyModuleWeightsException() { }
    public EmptyModuleWeightsException(string message) : base(message) { }
    public EmptyModuleWeightsException(String message, Exception innerException) : base(message, innerException) { }
}