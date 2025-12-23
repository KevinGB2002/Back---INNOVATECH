using Microsoft.AspNetCore.Mvc;

namespace OrderService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        [HttpGet("health")]
        public IActionResult GetHealthStatus()
        {
            return Ok(new { status = "Order Service OK" });
        }
    }
}
