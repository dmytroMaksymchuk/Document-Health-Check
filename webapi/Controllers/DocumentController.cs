using Microsoft.AspNetCore.Connections;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.Numerics;
using webapi.Data;
using webapi.DocumentModule;
using webapi.NewFolder;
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
    public ActionResult Submit(SubmissionRequest request)
    {
        ModuleResponse score;
        try
        {
           score = _documentService.ProcessFile(request.GetFile(), request.GetModuleWeights());
        } catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status400BadRequest, ex.Message);
        }

        return StatusCode(StatusCodes.Status200OK, score);
    }

}
