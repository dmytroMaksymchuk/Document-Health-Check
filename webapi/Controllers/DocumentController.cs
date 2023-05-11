using Microsoft.AspNetCore.Connections;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.Numerics;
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
    public ActionResult Submit(IFormFile file)
    {

        int score;
        try
        {
           score = _documentService.ProcessFile(file);
        } catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status400BadRequest, ex.Message);
        }

        return StatusCode(StatusCodes.Status200OK, score);
    }

    [HttpGet]
    public ActionResult GetModules()
    {
        return StatusCode(StatusCodes.Status501NotImplemented, new List<String> {"Module1", "Module2"});
    }
}
