using webapi.Exceptions;

namespace webapi.Services
{
    public class DocumentService
    {
        private HashSet<String> acceptedFileTypes;

        public DocumentService() 
        {
            acceptedFileTypes = new HashSet<String>
            {
                //.docx files
                "application/vnd.openxmlformats-officedocument.wordprocessingml.document"
            };
        }
        public int ProcessFile(IFormFile file)
        {
            if (!(acceptedFileTypes.Contains(file.ContentType)))
            {
                throw new InvalidFileTypeException("Expected: .docx, received: " + file.ContentType.Replace("application/", ""));
            }
            Console.WriteLine(file.ContentType);
            return 1;
        }
    }
}
