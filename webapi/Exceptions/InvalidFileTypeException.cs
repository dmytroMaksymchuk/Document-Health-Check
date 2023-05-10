namespace webapi.Exceptions
{
    public class InvalidFileTypeException : Exception
    {
        public InvalidFileTypeException() { }
        public InvalidFileTypeException(string message) : base(message) { }
        public InvalidFileTypeException(String message, Exception innerException) : base(message, innerException) { }
    }
}
