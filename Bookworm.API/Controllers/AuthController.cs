using Bookworm.DTO.Users;
using Bookworm.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bookworm.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("signup")]
        public async Task<IActionResult> Signup(UserSignupDto dto)
        {
            var result = await _authService.SignupAsync(dto);
            return Ok(result);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(UserLoginDto dto)
        {
            var result = await _authService.LoginAsync(dto);
            return Ok(result);
        }

        [Authorize]
        [HttpPost("logout")]
        public async Task<IActionResult> Logout([FromServices] IAuthService authServices)
        {
            var token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
            await authServices.LogoutAsync(token);
            return Ok(new { message = "Logged out successfully" });
        }
    }
}
