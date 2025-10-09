using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Taskonemvc.Filters
{
    public class CheckUserFilter : Attribute, IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var userRole = context.HttpContext.Request.Headers["User-Role"].FirstOrDefault();

            if (userRole != "Student")
            {

                var logger = context.HttpContext.RequestServices.GetService(typeof(ILogger<CheckUserFilter>)) as ILogger;
                logger?.LogWarning("Authorization failed: 'User-Role' header is missing or not 'Student'. Value received: {Role}", userRole ?? "NULL/MISSING");

                context.Result = new UnauthorizedResult();
            }
        }
    }
}