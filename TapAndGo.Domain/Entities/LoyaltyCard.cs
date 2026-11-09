using TapAndGo.Domain.Common;

namespace TapAndGo.Domain.Entities
{
    public class LoyaltyCard : BaseEntity
    {
        public Guid UserId {  get; set; }
        public Guid MerchantId { get; set; }
        public Merchant Merchant { get; set; } = null!;
        public string CardNumber { get; set; } = string.Empty;
        public ICollection<Coupon> Coupons { get; set; } = new List<Coupon>();

    }
}
