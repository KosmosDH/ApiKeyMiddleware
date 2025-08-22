using Microsoft.AspNetCore.Mvc;

namespace ApiKeyMiddleware.Controllers
{
    [ApiController]
    [Route("/")]
    public class HomeController : ControllerBase
    {
        [HttpGet]
        public IActionResult Index()
        {
            return Ok();
        }
    }
}
