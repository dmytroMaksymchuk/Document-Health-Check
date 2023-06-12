namespace webapi.Exceptions;

/// <summary>
/// Exception class for when the given weights for evaluating a document do not add up to 100
/// </summary>
public class IncorrectWeightTotalException : ApiException
{

    /// <summary>
    /// Default parameter-less exception constructor
    /// </summary>
    public IncorrectWeightTotalException() { }

    /// <summary>
    /// Constructor with a custom message
    /// </summary>
    /// <param name="message">Custom message to show when this exception is thrown</param>
    public IncorrectWeightTotalException(string message) : base(message) { }

    /// <summary>
    /// Constructor with a custom message and an inner exception that invoked the throwing of this exception
    /// </summary>
    /// <param name="message">Custom message to show when this exception is thrown</param>
    /// <param name="innerException">The exception that invoked this exception</param>
    public IncorrectWeightTotalException(string message, Exception innerException) : base(message, innerException) { }
}