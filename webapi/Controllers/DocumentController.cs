using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using webapi.Data.DTO;
using webapi.Data.Transferobjects;
using webapi.Services;
using webapi.Exceptions.ExceptionFilters;
namespace webapi.Controllers;

/// <summary>
/// Controller for all api endpoints that have something to do with handling documents
/// </summary>
[ApiController]
[UncaughtExceptionFilter]
[Route("api/[Controller]")]
public class DocumentController : ControllerBase
{

    /// <summary>
    /// Service which handles all of the business logic behind the api endpoints of this controller
    /// </summary>
    private readonly DocumentService _documentService;

    /// <summary>
    /// Constructor for the Controller
    /// </summary>
    /// <param name="documentService">The documentService for handling the business logic</param>
    public DocumentController(DocumentService documentService) 
    {
        _documentService = documentService;
    }

    /// <summary>
    /// Endpoint to upload a document and get a score
    /// </summary>
    /// <body name="moduleWeights"></body>
    /// <body name="file"></body>
    /// <returns>Module response containing results of all selected modules</returns>
    /// <remarks>
    /// Perform a sample POST request
    ///     
    ///     POST /document
    ///     {
    ///         "readability": 100
    ///     }
    ///     
    /// And upload a multipart .docx file
    /// </remarks>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult Submit([FromForm] [ModelBinder(typeof(DictionaryBinder))] Dictionary<string, decimal> moduleWeights, IFormFile file)
    {
        ModuleResponse score;

        try
        {
            score = _documentService.ProcessFile(file, moduleWeights);
        } catch (ApiException ex)
        {
            return StatusCode(StatusCodes.Status400BadRequest, ex.Message);
        }

        return StatusCode(StatusCodes.Status200OK, score);
    }

    /// <summary>
    /// Endpoint for getting all the available modules for a specific document
    /// </summary>
    /// <returns>The list of the  available modules for the given document</returns>
    /// <remarks>
    /// Perform a sample POST request
    ///     
    ///     POST /document
    ///     
    /// Upload a correct .docx file
    /// </remarks>
    [HttpPost("available")]
    public ActionResult GetAvailableModules(IFormFile file)
    {
        try
        {
            return StatusCode(StatusCodes.Status200OK, _documentService.FindAvailableModules(file));
        }
        catch (ApiException ex)
        {
            return StatusCode(StatusCodes.Status400BadRequest, ex.Message);
        }
        
    }

    /// <summary>
    /// Endpoint for checking whether a specific document can be parsed
    /// </summary>
    /// <returns> Status code 200 if a parser is found </returns>
    /// <remarks>
    /// Perform a sample POST request
    ///     
    ///     POST /document
    ///     
    /// Upload a file
    /// </remarks>
    [HttpPost("isValidFile")]
    public ActionResult IsValidFile(IFormFile file)
    {
        try
        {
            Boolean result = _documentService.IsValidFile(file);
        }
        catch (ApiException ex)
        {
            return StatusCode(StatusCodes.Status400BadRequest, ex.Message);
        }

        return StatusCode(StatusCodes.Status200OK, true);
    }
}
