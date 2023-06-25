using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Moq;
using webapi.Exceptions.ExceptionFilters;

namespace webapiTests.Exceptions.ExceptionFilters;

[TestClass()]
public class UncaughtExceptionFilterTests
{
    [TestMethod()]
    public void OnExceptionTest()
    {
        ActionContext actionContext = new ActionContext()
        {
            ActionDescriptor = new ActionDescriptor(),
            HttpContext = new DefaultHttpContext(),
            RouteData = new RouteData()
        };
        Mock<ExceptionContext> context = new Mock<ExceptionContext>(actionContext, new List<IFilterMetadata>());
        context.SetupSet(x => x.ExceptionHandled = It.IsAny<bool>()).Verifiable();
        UncaughtExceptionFilter filter = new UncaughtExceptionFilter();

        filter.OnException(context.Object);

        context.VerifySet(x => x.ExceptionHandled = It.IsAny<bool>(), Times.Once);
    }
}