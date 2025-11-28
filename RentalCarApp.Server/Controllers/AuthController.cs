using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RentalCarApp.Server.Interfaces;
using Shared.Models.Request;
using Shared.Models.Requests;
using Shared.Models.Response;

namespace RentalCarApp.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(IAuthService authService, ILogger<AuthController> logger)
        {
            _authService = authService;
            _logger = logger;
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<ActionResult<ResponseBase<LoginResponse>>> Login([FromBody] LoginRequest request)
        {
            var response = await _authService.LoginAsync(request);
            return Ok(ResponseBase<LoginResponse>.SuccessResponse(response));
        }

        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<ActionResult<ResponseBase<string>>> Register([FromBody] RegisterRequest request)
        {
            var response = await _authService.RegisterAsync(request);
            return Ok(ResponseBase<string>.SuccessResponse(response));
        }

        [HttpPost("refresh")]
        [AllowAnonymous]
        public async Task<ActionResult<LoginResponse>> RefreshToken()
        {
            var response = await _authService.RefreshTokenAsync();
            return Ok(ResponseBase<LoginResponse>.SuccessResponse(response));
        }

        [HttpPost("revoke")] //logout
        [AllowAnonymous]
        public async Task<ActionResult> RevokedToken()
        {
            var response = await _authService.RevokeTokenAsync();
            return Ok(ResponseBase<bool>.SuccessResponse(response));
        }

        [HttpGet("me")]
        [Authorize]
        public async Task<ActionResult<UserProfileResponse>> GetCurrentUser()
        {
            var response = await _authService.GetUserByUsername(User);
            return Ok(ResponseBase<UserProfileResponse>.SuccessResponse(response));
        }
    }
}
