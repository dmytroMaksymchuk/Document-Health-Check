using webapi.Data.DTO;
using webapi.DocumentModule;
using webapi.DocumentParsers;
using webapi.Exceptions;
using webapi.FeatureExtractors;

namespace webapi.Services
{
    public class DocumentService
    {
        private readonly ModuleService _moduleService;

        private static readonly Dictionary<String, Type> AcceptedFileTypes = new()
        {
            { "application/vnd.openxmlformats-officedocument.wordprocessingml.document", typeof(WordDocumentParser) } // .docx
        };

        public DocumentService(ModuleService moduleService)
        {
            _moduleService = moduleService;
        }

        public virtual ModuleResponse ProcessFile(IFormFile file, Dictionary<String, decimal> moduleWeights)
        {
            if (!(AcceptedFileTypes.ContainsKey(file.ContentType)))
            {
                // TODO more descriptive error messages
                throw new InvalidFileTypeException("Expected: .docx, received: " + file.ContentType.Replace("application/", ""));
            }

            Type parserType = AcceptedFileTypes.GetValueOrDefault(file.ContentType);
            DocumentParser parser;
            try
            {
                parser = (DocumentParser) Activator.CreateInstance(parserType, file);
            } catch (Exception ex)
            {
                throw new Exception(ex.InnerException.Message);
            }
            
            return _moduleService.EvaluateDocument(parser, moduleWeights);
        }
    }
}
