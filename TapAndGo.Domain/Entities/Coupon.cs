using System;
using System.Collections.Generic;
using System.Text;
using TapAndGo.Domain.Common;
using TapAndGo.Domain.Enums;

namespace TapAndGo.Domain.Entities
{
    public class Coupon : BaseEntity
    {
        public Guid LoyaltyCardId { get; set; }
        public LoyaltyCard LoyaltyCard { get; set; } = null!;
        public string Title { get; set; } = string.Empty;
        public DiscountType DiscountType { get; set; }
        public decimal Value { get; set; }
        public decimal? MinPurchaseAmount { get; set; }
        public DateTime ValidUntil { get; set; }
        public DateTime? UsedAt { get; set; }

        public bool CanBeUsed(DateTime now, decimal purchaseAmount)
        {
            if (UsedAt is not null) return false;
            if (now > ValidUntil) return false;
            if (MinPurchaseAmount is not null && purchaseAmount < MinPurchaseAmount)
                return false;
            return true;
        }

        public decimal CalculateDiscount(decimal purchaseAmount)
        {
            var discount = DiscountType == DiscountType.Percent
                ? Math.Round(purchaseAmount * Value / 100m, 2, MidpointRounding.AwayFromZero)
                : Value;

            return Math.Min(discount, purchaseAmount);
        }
    }
}
