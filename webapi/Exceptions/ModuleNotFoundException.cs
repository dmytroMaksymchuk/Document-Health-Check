namespace webapi.Exceptions;

public class ModuleNotFoundException : Exception
{
    public ModuleNotFoundException() { }
    public ModuleNotFoundException(string message) : base(message) { }
    public ModuleNotFoundException(String message, Exception innerException) : base(message, innerException) { }
}