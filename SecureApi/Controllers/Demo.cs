using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace SecureApi.Controllers
{
    [Route("demo")]
    [ApiController]
    public class Demo : ControllerBase
    {
        [Authorize(Roles = "Admin")]
        [HttpGet("secure")]
        public IActionResult GetSecureData()
        {
            return Ok("This is secure data from Admin.");
        }

    }
}
