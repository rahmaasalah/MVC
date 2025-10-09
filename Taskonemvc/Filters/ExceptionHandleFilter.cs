using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Net;

namespace Taskonemvc.Filters
{
    public class ExceptionHandleFilter : IExceptionFilter
    {
        private readonly ILogger<ExceptionHandleFilter> _logger;

        public ExceptionHandleFilter(ILogger<ExceptionHandleFilter> logger)
        {
            _logger = logger;
        }

        public void OnException(ExceptionContext context)
        {
            _logger.LogError(context.Exception, "A general error was caught by ExceptionHandleFilter for path: {Path}", context.HttpContext.Request.Path);

            context.ExceptionHandled = true;

            context.Result = new ContentResult()
            {
                StatusCode = (int)HttpStatusCode.InternalServerError,
                ContentType = "text/html",
                Content = "<h1>An unexpected error occurred. (Handled by Exception Filter)</h1><p>Please check the logs for details.</p>"
            };
        }
    }
}