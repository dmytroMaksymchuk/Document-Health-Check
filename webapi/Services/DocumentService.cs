using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.Packaging;
using webapi.Exceptions;
using webapi.FeatureExtractors;

namespace webapi.Services
{
    public class DocumentService
    {
        private readonly HashSet<String> acceptedFileTypes;

        public DocumentService() 
        {
<<<<<<< webapi/Services/DocumentService.cs
            WordDocumentParser parser;
            try
=======
            acceptedFileTypes = new HashSet<String>
            {
                //.docx files
                "application/vnd.openxmlformats-officedocument.wordprocessingml.document"
            };
        }
        public virtual int ProcessFile(IFormFile file)
        {
            if (!(acceptedFileTypes.Contains(file.ContentType)))
>>>>>>> webapi/Services/DocumentService.cs
            {
                parser = new WordDocumentParser(file);
            } catch (InvalidFileTypeException ex)
            {
                Console.WriteLine(ex.Message);
                return -1;
            }
<<<<<<< webapi/Services/DocumentService.cs

            Console.WriteLine(parser.getFirstTableFirstRow().ElementAt(0));
            Console.WriteLine(parser.getFirstTableFirstRow().ElementAt(1));
            Console.WriteLine(parser.getFirstTableFirstRow().ElementAt(2));
=======
>>>>>>> webapi/Services/DocumentService.cs
            return 1;
        }
    }
}
