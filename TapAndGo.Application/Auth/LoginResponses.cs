namespace TapAndGo.Application.Auth;

public record LoginChallengeResponse(string LoginTicket, string Message);

public record LoginSuccessResponse(string AccessToken, DateTime ExpiresAt, Guid UserId, string Email, string FullName);