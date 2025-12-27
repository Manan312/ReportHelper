using Microsoft.AspNetCore.Mvc;
using ReportHelperAPI.Exceptions;

namespace ReportHelperAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SSRSController : ControllerBase
    {
        [HttpPost("CheckConnection")]
        public IActionResult CheckConnection([FromBody])
    }
}
