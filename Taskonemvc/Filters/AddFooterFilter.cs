using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Mvc;

namespace Taskonemvc.Filters
{
    public class AddFooterFilter : ActionFilterAttribute
    {
        public override void OnResultExecuting(ResultExecutingContext context)
        {
            if (context.Result is ViewResult viewResult)
            {
                if (viewResult.ViewData.Model != null)
                {
                    viewResult.ViewData["FooterDate"] = $"Generated on: {DateTime.Now.ToShortDateString()} at {DateTime.Now.ToLongTimeString()}";
                }
            }
            base.OnResultExecuting(context);
        }
    }
}