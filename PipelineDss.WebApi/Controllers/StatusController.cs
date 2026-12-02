using Microsoft.AspNetCore.Mvc;

namespace PipelineDss.WebApi.Controllers;

[ApiController]
[Route("api/status")]
public class StatusController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            application = "PipelineDss.WebApi",
            status = "running"
        });
    }
}
