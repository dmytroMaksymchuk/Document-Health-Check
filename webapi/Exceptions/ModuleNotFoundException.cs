namespace webapi.Exceptions;

/// <summary>
/// Exception class for when one of the selected modules was not found or did not exist
/// </summary>
public class ModuleNotFoundException : ApiException
{

    /// <summary>
    /// Default parameter-less exception constructor
    /// </summary>
    public ModuleNotFoundException() { }

    /// <summary>
    /// Constructor with a custom message
    /// </summary>
    /// <param name="message">Custom message to show when this exception is thrown</param>
    public ModuleNotFoundException(string message) : base(message) { }

    /// <summary>
    /// Constructor with a custom message and an inner exception that invoked the throwing of this exception
    /// </summary>
    /// <param name="message">Custom message to show when this exception is thrown</param>
    /// <param name="innerException">The exception that invoked this exception</param>
    public ModuleNotFoundException(string message, Exception innerException) : base(message, innerException) { }
}