using Microsoft.AspNetCore.Mvc;
using OneView_API.DTO;
using OneView_API.BLL;

namespace OneView_API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class LoginController : ControllerBase
    {
        private readonly LoginService _loginService = new();

        [HttpPost]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            var response = _loginService.Authenticate(request);
            if (response == null) return Unauthorized(new { message = "Invalid credentials" });
            return Ok(response);
        }
    }
}
