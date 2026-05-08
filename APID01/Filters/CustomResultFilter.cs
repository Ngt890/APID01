using Microsoft.AspNetCore.Mvc.Filters;

namespace APID01.Filters
{
    public class CustomResultFilter : IResultFilter
    {
        //before request 
        public void OnResultExecuting(ResultExecutingContext context)
        {
            if (!context.HttpContext.Response.Headers.ContainsKey("X-Custom-Header"))
            {
                context.HttpContext.Response.Headers.Add("X-Custom-Header", "MyValue");
            }
        }

        public void OnResultExecuted(ResultExecutedContext context)
        {
            
        }
    }
}
