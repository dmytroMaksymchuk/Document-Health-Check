using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.Packaging;
using webapi.Exceptions;

namespace webapi.Services
{
    public class DocumentService
    {

        public int ProcessFile(IFormFile file)
        {
            if (file.ContentType != "application/vnd.openxmlformats-officedocument.wordprocessingml.document")
            {
                throw new InvalidFileTypeException("Expected: .docx, received: " +
                                                   file.ContentType.Replace("application/", ""));
            }

            var wordFile = ConvertFileToWordDocument(file);
            return 0;
        }

        private static WordprocessingDocument ConvertFileToWordDocument(IFormFile file)
        {
            using var stream = file.OpenReadStream();
            using var doc = WordprocessingDocument.Open(stream, false);
            return doc;
        }
    }
}
