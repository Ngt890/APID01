using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace APID01.Filters
{
    public class CustomExceptionFilter : IExceptionFilter
    {
        public void OnException(ExceptionContext context)
        {
          //General Message
            context.Result = new ObjectResult("Error occurred and detected using Filter ")
            {
                StatusCode = 500
            };
        }
    }
}
