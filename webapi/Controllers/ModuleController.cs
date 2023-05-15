using Microsoft.AspNetCore.Mvc;
using webapi.Services;

namespace webapi.Controllers;

[ApiController]
[Route("api/[Controller]")]
public class ModuleController : ControllerBase
{
    private readonly ModuleService _moduleService;

    public ModuleController(ModuleService moduleService)
    {
        _moduleService = moduleService;
    }

    [HttpGet]
    public ActionResult GetModules()
    {
        return StatusCode(StatusCodes.Status200OK, _moduleService.AvailableModules);
    }

}