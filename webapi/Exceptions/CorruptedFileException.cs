namespace webapi.Exceptions;

/// <summary>
/// Exception class for when the application tries to parse a document that is corrupted
/// </summary>
public class CorruptedFileException : ApiException
{

    /// <summary>
    /// Default parameter-less exception constructor
    /// </summary>
    public CorruptedFileException() { }

    /// <summary>
    /// Constructor with a custom message
    /// </summary>
    /// <param name="message">Custom message to show when this exception is thrown</param>
    public CorruptedFileException(string message) : base(message) { }

    /// <summary>
    /// Constructor with a custom message and an inner exception that invoked the throwing of this exception
    /// </summary>
    /// <param name="message">Custom message to show when this exception is thrown</param>
    /// <param name="innerException">The exception that invoked this exception</param>
    public CorruptedFileException(string message, Exception innerException) : base(message, innerException) { }
}