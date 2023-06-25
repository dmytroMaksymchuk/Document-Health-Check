namespace webapi.Exceptions;

/// <summary>
/// Abstract class for custom exceptions that are allowed to pass through an endpoint.
/// other exceptions are not allowed to and will show up as an unexpected error
/// </summary>
public abstract class ApiException : Exception
{

    /// <summary>
    /// Default parameterless constructor
    /// </summary>
    protected ApiException()
    {
    }

    /// <summary>
    /// Default constructor with a message
    /// </summary>
    /// <param name="message">The message to add</param>
    protected ApiException(string? message) : base(message)
    {
    }

    /// <summary>
    /// Default constructor with a message and an inner exception
    /// </summary>
    /// <param name="message">The message to add</param>
    /// <param name="innerException">The inner exception</param>
    protected ApiException(string? message, Exception? innerException) : base(message, innerException)
    {
    }
}
