using Microsoft.AspNetCore.Mvc;
using DTO.Health;
using BusinessLogic.Interface;

namespace OneViewAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class HealthController : ControllerBase
    {

        private readonly IHealthService _healthService;

        public HealthController(IHealthService healthService)
        {
            _healthService = healthService;
        }

        [HttpGet("")]
        public async Task<IActionResult> CheckDatabase()
        {
            bool canConnect = await _healthService.CheckDatabaseConnectionAsync();

            var response = new HealthResponse
            {
                ApiStatus = "Healthy",
                DbStatus = canConnect ? "Connected" : "Disconnected",
                CheckedAtUtc = DateTime.UtcNow
            };

            response.Details["Database"] = canConnect ? "Accessible" : "Not reachable";

            if (canConnect)
                return Ok(response);

            return StatusCode(500, response);
        }
    }
}

