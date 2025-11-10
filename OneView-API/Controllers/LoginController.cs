using BusinessLogic.Interface;
using DTO.Authentication;
using Microsoft.AspNetCore.Mvc;

namespace OneView_API.Controllers {
    [ApiController]
    [Route("[controller]")]
    public class LoginController : ControllerBase {
        private readonly ILoginService _loginService;

        public LoginController(ILoginService loginService) {
            _loginService = loginService;
        }

        [HttpPost]
        public IActionResult Login([FromBody] LoginRequest request) {
            var response = _loginService.Authenticate(request);
            return response == null ? Unauthorized(new { message = "Invalid credentials" }) : Ok(response);
        }
    }
}