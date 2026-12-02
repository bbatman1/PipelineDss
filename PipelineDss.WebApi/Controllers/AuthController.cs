using Microsoft.AspNetCore.Mvc;
using PipelineDss.WebApi.Services;
namespace PipelineDss.WebApi.Controllers;
[ApiController]
[Route("api/auth")]
public class AuthController(TokenService tokens, IWebHostEnvironment environment) : ControllerBase
{
    // Учебная выдача токенов без проверки личности. Только локальная демонстрация.
    [HttpPost("demo-token")]
    public IActionResult Create([FromQuery] string role = "guest")
    {
        if (!environment.IsDevelopment()) return NotFound();
        if (role != "guest" && role != "admin") return BadRequest("Роль: guest или admin.");
        return Ok(new { accessToken = tokens.Create(role), tokenType = "Bearer", expiresIn = 3600 });
    }
}
