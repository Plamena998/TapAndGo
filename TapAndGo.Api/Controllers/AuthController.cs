using Microsoft.AspNetCore.Mvc;
using TapAndGo.Application.Auth;
using TapAndGo.Application.Common.Interfaces;
using RegisterRequest = TapAndGo.Application.Auth.RegisterRequest;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.JsonWebTokens;

namespace TapAndGo.Api.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IIdentityService _identityService;
        private readonly ICurrentUserService _currentUser;
        public AuthController(IIdentityService identityService, ICurrentUserService currentUser)
        {
            _identityService = identityService;
            _currentUser = currentUser;
        }
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequest request, CancellationToken ct)
        {
            var result = await _identityService.RegisterAsync(request, ct);

            if (!result.Succeeded)
                return BadRequest(new { errors = result.Errors });

            return Accepted(new { message = "If registration is possible, you will receive a confirmation email." });
        }

        [HttpPost("confirm-email")]
        public async Task<IActionResult> ConfirmEmail(ConfirmEmailRequest request)
        {
            var result = await _identityService.ConfirmEmailAsync(request.UserId, request.Token);
            return result.Succeeded
                ? Ok(new { message = "Имейлът е потвърден." })
                : BadRequest(new { errors = result.Errors });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest request, CancellationToken ct)
        {
            var result = await _identityService.LoginAsync(request, ct);
            return result.Succeeded
                ? Ok(result.Value)
                : Unauthorized(new { errors = result.Errors });   // 401
        }

        [HttpPost("verify-code")]
        public async Task<IActionResult> VerifyCode(VerifyCodeRequest request)
        {
            var result = await _identityService.VerifyLoginCodeAsync(request);
            return result.Succeeded
                ? Ok(result.Value)
                : Unauthorized(new { errors = result.Errors });
        }

        [Authorize]
        [HttpGet("me")]
        public IActionResult Me()
        {
            return Ok(new
            {
                userId = _currentUser.UserId,
                email = User.FindFirstValue(JwtRegisteredClaimNames.Email),
                fullName = User.FindFirstValue(JwtRegisteredClaimNames.Name)
            });
        }
    }
}
