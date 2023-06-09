using System.Runtime.Serialization;

public abstract class ApiException : Exception
{
    protected ApiException()
    {
    }

    protected ApiException(string? message) : base(message)
    {
    }

    protected ApiException(SerializationInfo info, StreamingContext context) : base(info, context)
    {
    }

    protected ApiException(string? message, Exception? innerException) : base(message, innerException)
    {
    }
}