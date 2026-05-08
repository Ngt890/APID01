using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace APID01.Controllers

{
    
    [Route("api/[controller]")]
    [ApiController]
    public class ExceptionErrorController : ControllerBase
    {
        [HttpGet("test-error")]
        public IActionResult TestError()
        {
            throw new Exception("Test exception");
        }
    }
}
