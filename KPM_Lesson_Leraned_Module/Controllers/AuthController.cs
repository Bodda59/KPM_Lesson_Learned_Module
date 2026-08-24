using Application.DTOs;
using Application.Services.JWT;
using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;

namespace KPM_Lesson_Leraned_Module.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;

        public AuthController(AuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("Register")]
        public async Task<IActionResult> Register([FromBody] RegisterDTO dto)
        {
            var token = await _authService.Register(dto);
            if (token == null)
                return BadRequest("Username already taken.");
            return Ok(new { token });
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] LoginDTO dto)
        {
            var token = await _authService.Login(dto);
            if (token == null)
                return Unauthorized("Invalid credentials.");
            return Ok(new { token });
        }
    }
}