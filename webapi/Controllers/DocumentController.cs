using Microsoft.AspNetCore.Mvc;
using webapi.Data.DTO;
using webapi.Data.Transferobjects;
using webapi.Services;

namespace webapi.Controllers;


[ApiController]
[Route("api/[Controller]")]
public class DocumentController : ControllerBase
{
    private readonly DocumentService _documentService;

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
        } catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status400BadRequest, ex.Message);
        }

        return StatusCode(StatusCodes.Status200OK, score);
    }

}
