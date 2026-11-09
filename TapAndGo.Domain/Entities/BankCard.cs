
using TapAndGo.Domain.Common;
using TapAndGo.Domain.Enums;

namespace TapAndGo.Domain.Entities
{
    public class BankCard : BaseEntity
    {
        public Guid  UserId { get; set; } 
        public CardBrand Brand { get; set; } 
        public string Last4 { get; set; } = string.Empty;
        public int ExpiryMonth { get; set; }
        public int ExpiryYear { get; set; }
        public string HolderName { get; set; } = string.Empty;
        public bool IsBlocked { get; set; } = false;
        public bool IsDefault { get; set; } = false;

        public bool IsExpired(DateTime now) =>
            ExpiryYear < now.Year || (ExpiryYear == now.Year && ExpiryMonth < now.Month);   
    }
}
