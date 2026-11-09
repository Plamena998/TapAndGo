using TapAndGo.Domain.Common;

namespace TapAndGo.Domain.Entities;

public class PaymentToken : BaseEntity
{
    public Guid UserId { get; set; }
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public DateTime? UsedAt { get; set; }

    public bool IsValid(DateTime now) => UsedAt is null && now < ExpiresAt;
}