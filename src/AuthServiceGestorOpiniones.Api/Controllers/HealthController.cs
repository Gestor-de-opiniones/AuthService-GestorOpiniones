using Microsoft.AspNetCore.Mvc;

namespace AuthServiceGestorOpiniones.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult GetHealth()
    {
        var response = new
        {
            status = "Healthy",
            timestamp = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ"),
            service = "Gestor de Opiniones Authentication Service"
        };

        return Ok(response);
    }
}