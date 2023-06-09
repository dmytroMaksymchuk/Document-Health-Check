using Microsoft.AspNetCore.Mvc;
using webapi.Data.DTO;
using webapi.Exceptions;
using webapi.Exceptions.ExceptionFilters;
using webapi.Services;

namespace webapi.Controllers;

/// <summary>
/// Controller for handling all api requests for modules
/// </summary>
[ApiController]
[Route("api/[Controller]")]
[UncaughtExceptionFilter]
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
    /// Endpoint to get all modules
    /// </summary>
    /// <returns>A list of all modules</returns>
    [HttpGet]
    public ActionResult GetAllModules()
    {
        try
        {
            return StatusCode(StatusCodes.Status200OK, _moduleService.AvailableModules);
        }
        catch (AbstractCustomException ex)
        {
            return StatusCode(StatusCodes.Status400BadRequest, ex.Message);
        }
    }

}