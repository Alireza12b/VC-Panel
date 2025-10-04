using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace App.Endpoints.API.Controllers
{
    [ApiController]
    [Route("api/v1/cheat")]
    public class CheatController : Controller
    {
        [HttpGet("subscription/{license}")]
        public IActionResult GetSubscription(string license)
        {
            return Ok("");
        }
    }
}
