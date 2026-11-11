using System.ComponentModel.DataAnnotations;

namespace TapAndGo.Application.Auth;

public class VerifyCodeRequest
{
    [Required]
    public string LoginTicket { get; set; } = string.Empty;

    [Required, RegularExpression(@"^\d{6}$", ErrorMessage = "The code must be exactly 6 digits.")]
    public string Code { get; set; } = string.Empty;
}