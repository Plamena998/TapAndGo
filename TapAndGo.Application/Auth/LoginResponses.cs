namespace TapAndGo.Application.Auth;

public record LoginChallengeResponse(string LoginTicket, string Message);

public record LoginSuccessResponse(Guid UserId, string Email, string FullName);