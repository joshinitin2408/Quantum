using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Quantum.API.HelperFunctions;
using Quantum.API.Models.Request;
using Quantum.API.Service.I;

namespace Quantum.API.Controllers
{
    [AllowAnonymous]
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IConfiguration _configuration;
        public AuthController(IAuthService authService, IConfiguration configuration)
        {
            _authService = authService;
            _configuration = configuration;
        }
        [HttpPost("SignUp")]
        public async Task<IActionResult> SignUp([FromBody] UserRequest user)
        {
            var success = await _authService.SignUp(user);
            if (success)
            {
                return Ok(new { Message = "User successfully signed up." });
            }
            return BadRequest(new { Message = "Failed to sign up. Please check the provided details and try again." });
        }
        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest loginRequest)
        {
            var user = await _authService.Login(loginRequest.Email, loginRequest.Password);
            if (user != null)
            {
                var token = AuthHelper.GenerateToken(user.Id.ToString(), user.Username, _configuration);
                return Ok(new { token = token });
                // Return JWT token here if implemented
            }
            return Unauthorized(new { Message = "Invalid credentials." });
        }
    }
}
