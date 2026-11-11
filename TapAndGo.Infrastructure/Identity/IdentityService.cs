using Azure.Core;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using TapAndGo.Application.Auth;
using TapAndGo.Application.Common.Interfaces;
using TapAndGo.Application.Common.Models;

namespace TapAndGo.Infrastructure.Identity
{
  
    public class IdentityService : IIdentityService
    {  
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IEmailSender _emailSender;
        private readonly IConfiguration _configuration;
        private readonly JwtTokenGenerator _jwtTokenGenerator;
        private readonly ITimeLimitedDataProtector _ticketProtector;

        public IdentityService(
            UserManager<ApplicationUser> userManager,
            IEmailSender emailSender,
            IConfiguration configuration,
            IDataProtectionProvider dataProtectionProvider,
            JwtTokenGenerator jwtTokenGenerator)      // ← нов параметър
        {
            _userManager = userManager;
            _jwtTokenGenerator = jwtTokenGenerator;
            _emailSender = emailSender;
            _configuration = configuration;
            _ticketProtector = dataProtectionProvider
                .CreateProtector("TapAndGo.LoginTicket")
                .ToTimeLimitedDataProtector();
        }

        public IdentityService(UserManager<ApplicationUser> userManager,
            IEmailSender emailSender, IConfiguration configuration)
        {
            this._configuration = configuration;
            this._emailSender = emailSender;
            this._userManager = userManager;
        }

        public async Task<Result> ConfirmEmailAsync(Guid userId, string token)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if(user is null)
            {
                return Result.Failure(["Invalid or expired link."]);
            }

            string decodedToken;

            try
            {
                decodedToken = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(token));
            }
            catch(FormatException)
            {
                return Result.Failure(["Invalid or expired link."]);
            }

            var result = await _userManager.ConfirmEmailAsync(user, decodedToken);
            return result.Succeeded
                ? Result.Success()
                : Result.Failure(["Invalid or expired link."]);
        }

        public async Task<Result> RegisterAsync(RegisterRequest request, CancellationToken ct = default)
        {
            var existing = await _userManager.FindByEmailAsync(request.Email);
            if(existing is not null)
            {
                return Result.Success();
            }

            var user = new ApplicationUser
            {
                UserName = request.Email,
                Email = request.Email,
                FullName = request.FullName,
            };

            var result = await _userManager.CreateAsync(user, request.Password);
            if (!result.Succeeded) 
            {
                return Result.Failure(result.Errors.Select(e => e.Description));
            }

            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));

            var baseUrl = _configuration["Frontend:BaseUrl"];
            var link = $"{baseUrl}/confirm-email?userId={user.Id}&token={encodedToken}";

            var safeName = WebUtility.HtmlEncode(user.FullName);

            await _emailSender.SendAsync(user.Email, "Confirm your email for Tap&Go",
                $"<p>Hi, {safeName}!</p><p><a href=\"{link}\">Confirm your email</a></p>",
            ct);

            return Result.Success();
        }

        public async Task<Result<LoginChallengeResponse>> LoginAsync(LoginRequest request, CancellationToken ct = default)
        {
            const string invalidCredentials = "Invalid email or password.";

            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user is null)
                return Result<LoginChallengeResponse>.Failure([invalidCredentials]);

            if (await _userManager.IsLockedOutAsync(user))
                return Result<LoginChallengeResponse>.Failure(["Too many failed attempts. Try again later."]);

            if (!await _userManager.CheckPasswordAsync(user, request.Password))
            {
                await _userManager.AccessFailedAsync(user);   // +1 грешен опит; на 5-ия → заключване
                return Result<LoginChallengeResponse>.Failure([invalidCredentials]);
            }

            // Паролата е вярна, НО още не нулираме броя грешни опити (виж урока)

            if (!user.EmailConfirmed)
                return Result<LoginChallengeResponse>.Failure(["Please confirm your email first."]);

            var code = await _userManager.GenerateTwoFactorTokenAsync(user, TokenOptions.DefaultEmailProvider);

            await _emailSender.SendAsync(
                user.Email!,
                "Your Tap&Go login code",
                $"<p>Your login code is <strong>{code}</strong>.</p>" +
                "<p>If you did not try to log in, change your password.</p>",
                ct);

            var ticket = _ticketProtector.Protect(user.Id.ToString(), TimeSpan.FromMinutes(5));

            return Result<LoginChallengeResponse>.Success(
                new LoginChallengeResponse(ticket, "We sent a 6-digit code to your email."));
        }

        public async Task<Result<LoginSuccessResponse>> VerifyLoginCodeAsync(VerifyCodeRequest request)
        {
            const string invalidCode = "Invalid or expired code.";

            string userId;
            try
            {
                userId = _ticketProtector.Unprotect(request.LoginTicket);
            }
            catch (CryptographicException)   // подправен или изтекъл билет
            {
                return Result<LoginSuccessResponse>.Failure(["Your session expired. Please log in again."]);
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user is null)
                return Result<LoginSuccessResponse>.Failure([invalidCode]);

            if (await _userManager.IsLockedOutAsync(user))
                return Result<LoginSuccessResponse>.Failure(["Too many failed attempts. Try again later."]);

            var isValid = await _userManager.VerifyTwoFactorTokenAsync(
                user, TokenOptions.DefaultEmailProvider, request.Code);

            if (!isValid)
            {
                await _userManager.AccessFailedAsync(user);   // грешният код също се брои!
                return Result<LoginSuccessResponse>.Failure([invalidCode]);
            }

            // Чак сега, след пълен успешен вход, нулираме брояча
            await _userManager.ResetAccessFailedCountAsync(user);

            await _userManager.ResetAccessFailedCountAsync(user);

            var (accessToken, expiresAt) = _jwtTokenGenerator.Generate(user);

            return Result<LoginSuccessResponse>.Success(
                new LoginSuccessResponse(accessToken, expiresAt, user.Id, user.Email!, user.FullName));
        }
    }
}
