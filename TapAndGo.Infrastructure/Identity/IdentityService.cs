using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Net;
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
    }
}
