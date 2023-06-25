namespace webapi.Exceptions;

/// <summary>
/// Exception class for when an unsupported file type is used for the document that needs to be evaluated
/// </summary>
public class UnsupportedFileTypeException : ApiException
{

    /// <summary>
    /// Default parameter-less exception constructor
    /// </summary>
    public UnsupportedFileTypeException() { }

    /// <summary>
    /// Constructor with a custom message
    /// </summary>
    /// <param name="message">Custom message to show when this exception is thrown</param>
    public UnsupportedFileTypeException(string message) : base(message) { }

    /// <summary>
    /// Constructor with a custom message and an inner exception that invoked the throwing of this exception
    /// </summary>
    /// <param name="message">Custom message to show when this exception is thrown</param>
    /// <param name="innerException">The exception that invoked this exception</param>
    public UnsupportedFileTypeException(string message, Exception innerException) : base(message, innerException) { }
}