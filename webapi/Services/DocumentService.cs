using webapi.Data.DTO;
using webapi.DocumentParsers;
using webapi.Exceptions;

namespace webapi.Services;

/// <summary>
/// Service handling all the business logic behind the DocumentController
/// </summary>
public class DocumentService
{

    /// <summary>
    /// The moduleService to send the document to for evaluating
    /// </summary>
    private readonly ModuleService _moduleService;

    /// <summary>
    /// Dictionary holding all supported fileTypes and their parser
    /// </summary>
    private static readonly Dictionary<string, Type> AcceptedFileTypes = new()
    {
        { "application/vnd.openxmlformats-officedocument.wordprocessingml.document", typeof(WordDocumentParser) } // .docx
    };

    /// <summary>
    /// Constructor for this service
    /// </summary>
    /// <param name="moduleService">The moduleService which handles the evaluating a document</param>
    public DocumentService(ModuleService moduleService)
    {
        _moduleService = moduleService;
    }

    /// <summary>
    /// Processes the request to evaluate a document
    /// </summary>
    /// <param name="file">The file to evaluate</param>
    /// <param name="moduleWeights">The chosen modules to evaluate on with their weights</param>
    /// <returns>A ModuleResponse holding all found metrics and scores after evaluating the document</returns>
    /// <exception cref="UnsupportedFileTypeException">When the fileType is not supported by the application</exception>
    /// <exception cref="NotSupportedException">When no parser could be found for the given document type</exception>
    public virtual ModuleResponse ProcessFile(IFormFile file, Dictionary<string, decimal> moduleWeights)
    {
        if (!(AcceptedFileTypes.ContainsKey(file.ContentType)))
        {
            // TODO more descriptive error messages
            throw new UnsupportedFileTypeException("Filetype not supported. Recieved: " + file.ContentType);
        }

        Type parserType = AcceptedFileTypes.GetValueOrDefault(file.ContentType);
        DocumentParser parser;
        try
        {
            parser = (DocumentParser) Activator.CreateInstance(parserType, file);
        } catch (Exception ex)
        {
            throw new NotSupportedException("No compatible parser found", ex.InnerException);
        }
            
        return _moduleService.EvaluateDocument(parser, moduleWeights);
    }
}