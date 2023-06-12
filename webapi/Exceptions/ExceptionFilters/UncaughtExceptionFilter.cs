using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace webapi.Exceptions.ExceptionFilters;

/// <summary>
/// Class to handle uncaught exceptions at the controllers of the application
/// When an uncaught exception propagates to the controller and isn't caught, then
/// information and stacktraces from the backend could leak to the user which is a
/// security issue. This class makes sure that when this happened it is only mentioned
/// to the user that an unexpected error happened server-side.
/// </summary>
public class UncaughtExceptionFilter : ExceptionFilterAttribute
{
    /// <summary>
    /// Makes sure that when an exception is returned by an endpoint, the message changes
    /// to something else indicating that an unexpected error was encountered.
    /// </summary>
    /// <param name="context">Context for the exception filter</param>
    public override void OnException(ExceptionContext context)
    {
        context.Result = new ObjectResult("Unexpected error encountered")
        {
            StatusCode = (int)HttpStatusCode.BadRequest
        };
        context.ExceptionHandled = true;

        base.OnException(context);
    }
}