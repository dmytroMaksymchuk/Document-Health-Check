using Microsoft.AspNetCore.Mvc;
using webapi.Services;

namespace webapi.Controllers;

/// <summary>
/// Controller for handling all api requests for modules
/// </summary>
[ApiController]
[Route("api/[Controller]")]
public class ModuleController : ControllerBase
{

    /// <summary>
    /// The service that handles all the business logic behind the api endpoints of this controller
    /// </summary>
    private readonly ModuleService _moduleService;

    /// <summary>
    /// Constructor for the controller
    /// </summary>
    /// <param name="moduleService">The moduleService handling all the business logic</param>
    public ModuleController(ModuleService moduleService)
    {
        _moduleService = moduleService;
    }

    /// <summary>
    /// Endpoint to get all available modules
    /// </summary>
    /// <returns>A list of all available modules</returns>
    [HttpGet]
    public ActionResult GetModules()
    {
        return StatusCode(StatusCodes.Status200OK, _moduleService.AvailableModules);
    }

}