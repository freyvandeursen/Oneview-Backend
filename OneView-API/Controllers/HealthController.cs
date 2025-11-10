using BusinessLogic.Interface;
using DTO.Utility;
using Microsoft.AspNetCore.Mvc;

namespace OneView_API.Controllers {
    [ApiController]
    [Route("[controller]")]
    public class HealthController : ControllerBase {

        private readonly IHealthService _healthService;

        public HealthController(IHealthService healthService) {
            _healthService = healthService;
        }

        [HttpGet("")]
        public async Task<IActionResult> CheckDatabase() {
            var canConnect = await _healthService.CheckDatabaseConnectionAsync();

            var response = new HealthResponse {
                ApiStatus = "Healthy",
                DbStatus = canConnect ? "Connected" : "Disconnected",
                CheckedAtUtc = DateTime.UtcNow
            };

            response.Details["Database"] = canConnect ? "Accessible" : "Not reachable";

            return canConnect ? Ok(response) : (IActionResult)StatusCode(500, response);
        }
    }
}