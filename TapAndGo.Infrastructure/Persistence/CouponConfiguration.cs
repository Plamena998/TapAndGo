using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;
using TapAndGo.Domain.Entities;

namespace TapAndGo.Infrastructure.Persistence
{
    public class CouponConfiguration : IEntityTypeConfiguration<Coupon>
    {
        //Title: макс. 150. Value и MinPurchaseAmount: точност (19, 4).
        //Връзка към LoyaltyCard чрез .WithMany(l => l.Coupons) с Cascade (изтриваш картата, купоните ѝ изчезват)
        public void Configure(EntityTypeBuilder<Coupon> builder)
        {
            builder.Property(p => p.Title).HasMaxLength(150);
            builder.Property(p => p.Value).HasPrecision(19, 4);
            builder.Property(p => p.MinPurchaseAmount).HasPrecision(19, 4);

            builder.HasOne(l => l.LoyaltyCard).WithMany(c => c.Coupons).OnDelete(DeleteBehavior.Cascade);
        }
    }
}
