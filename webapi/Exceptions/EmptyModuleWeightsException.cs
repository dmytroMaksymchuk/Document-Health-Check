namespace webapi.Exceptions;

/// <summary>
/// Exception class for when no module choices were received for evaluating a document
/// </summary>
public class EmptyModuleWeightsException : ApiException
{

    /// <summary>
    /// Default parameter-less exception constructor
    /// </summary>
    public EmptyModuleWeightsException() { }

    /// <summary>
    /// Constructor with a custom message
    /// </summary>
    /// <param name="message">Custom message to show when this exception is thrown</param>
    public EmptyModuleWeightsException(string message) : base(message) { }

    /// <summary>
    /// Constructor with a custom message and an inner exception that invoked the throwing of this exception
    /// </summary>
    /// <param name="message">Custom message to show when this exception is thrown</param>
    /// <param name="innerException">The exception that invoked this exception</param>
    public EmptyModuleWeightsException(string message, Exception innerException) : base(message, innerException) { }
}