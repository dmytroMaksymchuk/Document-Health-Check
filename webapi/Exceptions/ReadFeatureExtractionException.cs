namespace webapi.Exceptions;

/// <summary>
/// Exception class for when the application was not able to read features from a dataset
/// </summary>
public class ReadFeatureExtractionException : ApiException
{

    /// <summary>
    /// Default parameter-less exception constructor
    /// </summary>
    public ReadFeatureExtractionException() { }

    /// <summary>
    /// Constructor with a custom message
    /// </summary>
    /// <param name="message">Custom message to show when this exception is thrown</param>
    public ReadFeatureExtractionException(string message) : base(message) { }

    /// <summary>
    /// Constructor with a custom message and an inner exception that invoked the throwing of this exception
    /// </summary>
    /// <param name="message">Custom message to show when this exception is thrown</param>
    /// <param name="innerException">The exception that invoked this exception</param>
    public ReadFeatureExtractionException(string message, Exception innerException) : base(message, innerException) { }

}