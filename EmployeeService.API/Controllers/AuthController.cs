using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using EmployeeService.Application.Services;
using EmployeeService.Application.DTOs;
using Microsoft.AspNetCore.Authorization;

namespace EmployeeService.API.Controllers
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

        // Register: নতুন ইউজার তৈরি ও ইভেন্ট পাবলিশ
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            try
            {
                var result = await _authService.RegisterAsync(dto);
                return Ok(result);
            }
            catch (System.Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        // Login: টোকেন পেতে
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var result = await _authService.LoginAsync(dto);
            if (result == null) return Unauthorized();
            return Ok(result);
        }

        // Protected sample endpoint
        [HttpGet("me")]
        [Authorize]
        public IActionResult Me()
        {
            var sub = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ??
                      User.FindFirst(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub)?.Value;

            return Ok(new { subject = sub, claims = User.Claims });
        }
    }
}
