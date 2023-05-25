using Microsoft.AspNetCore.Mvc;
using webapi.Data.DTO;
using webapi.Data;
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

    [HttpPost]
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
