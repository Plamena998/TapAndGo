using TapAndGo.Domain.Common;
using TapAndGo.Domain.Enums;

namespace TapAndGo.Domain.Entities;

public class Merchant : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public MerchantCategory Category { get; set; }
    public decimal LoyaltyDiscountPercent { get; set; }

    public ICollection<LoyaltyCard> LoyaltyCards { get; set; } = new List<LoyaltyCard>();
}