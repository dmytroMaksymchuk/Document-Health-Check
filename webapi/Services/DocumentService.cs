using webapi.Exceptions;

namespace webapi.Services
{
    public class DocumentService
    {
        private readonly HashSet<String> acceptedFileTypes;

        public DocumentService() 
        {
            acceptedFileTypes = new HashSet<String>
            {
                //.docx files
                "application/vnd.openxmlformats-officedocument.wordprocessingml.document"
            };
        }
        public virtual int ProcessFile(IFormFile file)
        {
            if (!(acceptedFileTypes.Contains(file.ContentType)))
            {
                throw new InvalidFileTypeException("Expected: .docx, received: " + file.ContentType.Replace("application/", ""));
            }
            return 1;
        }
    }
}
