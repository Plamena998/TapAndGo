using TapAndGo.Domain.Common;
using TapAndGo.Domain.Enums;

namespace TapAndGo.Domain.Entities;

public class Payment : BaseEntity
{
    public Guid UserId { get; set; }

    public Guid MerchantId { get; set; }
    public Merchant Merchant { get; set; } = null!;

    public Guid BankCardId { get; set; }
    public BankCard BankCard { get; set; } = null!;

    public Guid? LoyaltyCardId { get; set; }
    public LoyaltyCard? LoyaltyCard { get; set; }

    public Guid? CouponId { get; set; }
    public Coupon? Coupon { get; set; }

    public decimal OriginalAmount { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal FinalAmount { get; set; }
    public string CurrencyCode { get; set; } = "EUR";
    public decimal AmountInEur { get; set; }

    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
    public Guid IdempotencyKey { get; set; }
}