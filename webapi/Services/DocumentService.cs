using webapi.Exceptions;

namespace webapi.Services
{
    public class DocumentService
    {

        public int processFile(IFormFile file)
        {
            if (file.ContentType != "application/vnd.openxmlformats-officedocument.wordprocessingml.document")
            {
                throw new InvalidFileTypeException("Expected: .docx, received: " + file.ContentType.Replace("application/", ""));
            }
            Console.WriteLine(file.ContentType);
            return 1;
        }
    }
}
