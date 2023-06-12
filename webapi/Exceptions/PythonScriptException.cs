namespace webapi.Exceptions;

public class PythonScriptException : ApiException
{
    public PythonScriptException(string message) : base(message) { }
    public PythonScriptException(String message, Exception innerException) : base(message, innerException) { }
}