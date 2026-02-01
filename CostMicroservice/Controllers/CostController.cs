using Microsoft.AspNetCore.Mvc;
using MathMicroservice.Client;

namespace CostMicroservice.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CostController : ControllerBase
    {
        private readonly IMathClient _mathClient;

        public CostController(IMathClient mathClient)
        {
            _mathClient = mathClient;
        }

        [HttpGet("Calculate")]
        public async Task<ActionResult<decimal>> Calculate(int width, int length, decimal costPerUnit)
        {
            int area = await _mathClient.MultiplyAsync(width, length);
            return Ok(area * costPerUnit);
        }
    }
}
