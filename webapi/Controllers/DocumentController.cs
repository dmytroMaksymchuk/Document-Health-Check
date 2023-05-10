using Microsoft.AspNetCore.Connections;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.Numerics;
using webapi.Services;

namespace webapi.Controllers;

[ApiController]
[Route("[Controller]")]
public class DocumentController : ControllerBase
{
    private readonly DocumentService _documentService;

    public DocumentController(DocumentService documentService) 
    {
        _documentService = documentService;
    }

    [HttpPost]
    public IActionResult submit(IFormFile file)
    {

        int score;
        try
        {
           score = _documentService.processFile(file);
        } catch (Exception ex)
        {
            return new ContentResult() { Content = ex.Message, StatusCode = StatusCodes.Status400BadRequest };
        }

        // Body + status
        return new ContentResult() { Content = score.ToString() , StatusCode = StatusCodes.Status200OK };

    }
}
