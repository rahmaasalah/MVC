using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Taskonemvc.Models;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Taskonemvc.Filters
{
    public class CheckDepartmentLocationFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (context.ActionArguments.ContainsKey("dep") && context.ActionArguments["dep"] is Department department)
            {
                if (department.Location != "EG" && department.Location != "USA")
                {
                    context.ModelState.AddModelError("Location", "Department Location must be 'EG' or 'USA'.");

                    var viewData = new ViewDataDictionary(new EmptyModelMetadataProvider(), context.ModelState)
                    {
                        Model = department
                    };

                    context.Result = new ViewResult()
                    {
                        ViewName = "Add2",
                        ViewData = viewData
                    };
                }
            }
            base.OnActionExecuting(context);
        }
    }
}