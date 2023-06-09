namespace webapi.Exceptions;

/// <summary>
/// Exception class for when a duplicate module is found when gathering all modules
/// </summary>
public class DuplicateModuleException : AbstractCustomException
{

    /// <summary>
    /// Default parameter-less exception constructor
    /// </summary>
    public DuplicateModuleException() { }

    /// <summary>
    /// Constructor with a custom message
    /// </summary>
    /// <param name="message">Custom message to show when this exception is thrown</param>
    public DuplicateModuleException(string message) : base(message) { }

    /// <summary>
    /// Constructor with a custom message and an inner exception that invoked the throwing of this exception
    /// </summary>
    /// <param name="message">Custom message to show when this exception is thrown</param>
    /// <param name="innerException">The exception that invoked this exception</param>
    public DuplicateModuleException(string message, Exception innerException) : base(message, innerException) { }
}