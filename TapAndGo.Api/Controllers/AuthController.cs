using Microsoft.AspNetCore.Mvc;
using TapAndGo.Application.Auth;
using TapAndGo.Application.Common.Interfaces;
using RegisterRequest = TapAndGo.Application.Auth.RegisterRequest;

namespace TapAndGo.Api.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
      private readonly IIdentityService _identityService;
        public AuthController(IIdentityService identityService) => _identityService = identityService;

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
    }
}
