using System.Reflection;
using webapi.Attributes;
using webapi.Data.DTO;
using webapi.DocumentModule;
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
    private readonly Dictionary<string, Type> _acceptedFileTypes;

    /// <summary>
    /// Constructor for this service
    /// </summary>
    /// <param name="moduleService">The moduleService which handles the evaluating a document</param>
    public DocumentService(ModuleService moduleService)
    {
        _moduleService = moduleService;
        _acceptedFileTypes = GetParsers();
    }

    /// <summary>
    /// Gets all the supported documentParsers on startup of the application and puts the
    /// specific contentType and the the Type of the parser in a dictionary for fast access
    /// </summary>
    /// <returns>The dictionary of the contentType and and the Tpe of the associated parser class</returns>
    private Dictionary<string, Type> GetParsers()
    {
        Dictionary<string, Type> result = new Dictionary<string, Type>();

        foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            foreach (Type type in assembly.GetTypes())
            {
                var attributes = (FileParserAttribute[]) type.GetCustomAttributes(typeof(FileParserAttribute), false);
                if (attributes != null && attributes.Length > 0)
                {
                    result.Add(attributes[0].FileContentType, type);
                }
            }
        }

        return result;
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
        CheckDocument(file);

        Type parserType = _acceptedFileTypes.GetValueOrDefault(file.ContentType);
        DocumentParser parser;
        try
        {
            string documentType = GetDocumentType(file);
            parser = (DocumentParser) Activator.CreateInstance(parserType, file, documentType);
        } catch (Exception ex)
        {
            throw new NotSupportedException("No compatible parser found", ex.InnerException);
        }
            
        return _moduleService.EvaluateDocument(parser, moduleWeights);
    }

    /// <summary>
    /// Checks if there exists a parser for this type of document
    /// </summary>
    /// <param name="file">The file</param>
    /// <returns>A Boolean indicating whether there exists a parser</returns>
    /// <exception cref="UnsupportedFileTypeException">When the fileType is not supported by the application</exception>
    public virtual Boolean CheckDocument(IFormFile file)
    {
        if (!_acceptedFileTypes.ContainsKey(file.ContentType))
        {
            throw new UnsupportedFileTypeException(file.ContentType + " file type is not supported");
        }

        return true;
    }

    /// <summary>
    /// Finds all the available modules for the documentType of the given document
    /// </summary>
    /// <param name="file">The file with the documentType</param>
    /// <returns>A list of the names of the modules that can evaluate the documentType
    /// of the given file</returns>
    public virtual List<string> FindAvailableModules(IFormFile file)
    {
        string documentType = GetDocumentType(file);
        HashSet<IModule> allModules = _moduleService.AvailableModules;

        List<string> result = new List<string>();

        foreach (IModule module in allModules)
        {
            if (module.AcceptedDocumentTypes[0] == "ALL"|| module.AcceptedDocumentTypes.Contains(documentType) )
            {
                result.Add(module.Name);
            }
        }

        return result;
    }

    /// <summary>
    /// Gets the type identifier of the given document
    /// </summary>
    /// <param name="file">The file to find the type of</param>
    /// <returns>The document type in string format</returns>
    private string GetDocumentType(IFormFile file)
    {
        return file.FileName.Split(' ')[0];
    }
}