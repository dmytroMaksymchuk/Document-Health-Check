using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace webapi.Exceptions.ExceptionFilters
{
    public class UncaughtExceptionFilter : ExceptionFilterAttribute
    {
        public override void OnException(ExceptionContext context)
        {

               context.Result = new ObjectResult("Unexpected error encountered")
               {
                   StatusCode = (int)HttpStatusCode.BadRequest
               };
               context.ExceptionHandled = true; // Set ExceptionHandled to true to prevent further exception handling
            

            base.OnException(context);
        }
    }
}