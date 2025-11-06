using Microsoft.AspNetCore.Mvc;
using OneView_API.DTO;
using OneView_API.BLL;
using BusinessLogic.Interface;

namespace OneView_API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class LoginController : ControllerBase
    {
        private readonly ILoginService _loginService;

        public LoginController(ILoginService loginService)
        {
            _loginService = loginService;
        }

        [HttpPost]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            var response = _loginService.Authenticate(request);
            if (response == null) return Unauthorized(new { message = "Invalid credentials" });
            return Ok(response);
        }
    }
}
