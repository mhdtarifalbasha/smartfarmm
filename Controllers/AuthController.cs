using Microsoft.AspNetCore.Mvc;
using SmartFarm.DTOs;
using SmartFarm.Services.Interfaces;

namespace SmartFarm.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            var user = await _authService.RegisterAsync(dto);
            if (user == null) { return BadRequest("email already existed"); }
            return Ok("user registered successfully");
        }


        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var token = await _authService.LoginAsync(dto);
            if (token == null) { return Unauthorized("invalid"); }
            return Ok(new {token});
        }
    }
}