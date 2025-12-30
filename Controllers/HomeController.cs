using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;

namespace RoutingDemo_API.Controllers
{
    [ApiController]

    [ApiVersion("1.0")]
    [ApiVersion("2.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class HomeController : ControllerBase
    {
        // VERSION 1.0
        [HttpGet]
        [MapToApiVersion("1.0")]
        public IActionResult IndexV1()
        {
            return Ok("This is the response from Version 1.0");
        }

        // VERSION 2.0
        [HttpGet]
        [MapToApiVersion("2.0")]
        public IActionResult IndexV2()
        {
            return Ok("This is the response from Version 2.0");
        }


    }
}