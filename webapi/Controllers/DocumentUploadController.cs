using Microsoft.AspNetCore.Connections;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.Numerics;

namespace webapi.Controllers;

[ApiController]
[Route("[Controller]")]
public class DocumentUploadController : ControllerBase
{
    [HttpPost]
    public IActionResult submit(IFormFile file)
    {
        Console.WriteLine(file.FileName);
        return NotFound();
    }
}
