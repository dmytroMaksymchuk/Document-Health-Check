namespace webapi.Exceptions;

/// <summary>
/// Exception class for when a given weight for a module to evaluate a document is negative or higher than 100
/// </summaryAbstractCustomException
public class IllegalWeightException : ApiException
{

    /// <summary>
    /// Default parameter-less exception constructor
    /// </summary>
    public IllegalWeightException() { }

    /// <summary>
    /// Constructor with a custom message
    /// </summary>
    /// <param name="message">Custom message to show when this exception is thrown</param>
    public IllegalWeightException(string message) : base(message) { }

    /// <summary>
    /// Constructor with a custom message and an inner exception that invoked the throwing of this exception
    /// </summary>
    /// <param name="message">Custom message to show when this exception is thrown</param>
    /// <param name="innerException">The exception that invoked this exception</param>
    public IllegalWeightException(string message, Exception innerException) : base(message, innerException) { }
}