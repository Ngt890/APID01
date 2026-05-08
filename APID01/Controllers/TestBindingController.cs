using Azure.Core;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace APID01.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestBindingController : Controller
    {

//      //firstSol
//        //must be required 
//        public IActionResult testId( [Required]int? id,string? name )
//        {
//            return Ok(new { id ,name });
//        }
//        //nullable +validation

//        public IActionResult testIdv02( int? id, string? name)
//        {
//            if (id == null)
//                return BadRequest();
//            return Ok(new { id, name });
//        }

//        //IF I DONT SEND IT MODELSTATEWILL BE INVALID SO WILL BE ERROR
//        public IActionResult testIdv03([FromRoute]int id, string? name)
//        {
          
//            return Ok(new { id, name });
//        }

//        [HttpGet("{id}")]
////        Why { id:int
////    } is BEST
//// 1. Prevents invalid requests early
////No controller execution at all → safer
//        //IF I DONT SEND IT MODELSTATEWILL BE INVALID SO WILL BE ERROR
//        public IActionResult testIdv04(int id, string? name)
//        {

//            return Ok(new { id, name });
//        }


    }
}
