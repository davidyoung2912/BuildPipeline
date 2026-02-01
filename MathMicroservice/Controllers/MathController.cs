using Microsoft.AspNetCore.Mvc;

namespace MathMicroservice.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class MathController : ControllerBase
    {
        [HttpGet("Add")]
        public ActionResult<int> Add(int a, int b)
        {
            return Ok(a + b);
        }

        [HttpGet("Subtract")]
        public ActionResult<int> Subtract(int a, int b)
        {
            return Ok(a - b);
        }

        [HttpGet("Multiply")]
        public ActionResult<int> Multiply(int a, int b)
        {
            return Ok(a * b);
        }
    }
}
