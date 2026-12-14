using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ASP.NETCORE_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BenchmarkController : ControllerBase
    {
        [HttpGet("static")]
        public async Task<ActionResult<string>> GetStaticResponse()
        {
            return "Static response";
        }
    }
}
