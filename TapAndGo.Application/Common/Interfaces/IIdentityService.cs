using System;
using System.Collections.Generic;
using System.Text;
using TapAndGo.Application.Common.Models;
using TapAndGo.Application.Auth;

namespace TapAndGo.Application.Common.Interfaces
{
    public interface IIdentityService
    {
        Task<Result> RegisterAsync(RegisterRequest request, CancellationToken ct = default);
        Task<Result> ConfirmEmailAsync(Guid userId, string token);
        Task<Result<LoginChallengeResponse>> LoginAsync(LoginRequest request, CancellationToken ct = default);
        Task<Result<LoginSuccessResponse>> VerifyLoginCodeAsync(VerifyCodeRequest request);
    }
}
