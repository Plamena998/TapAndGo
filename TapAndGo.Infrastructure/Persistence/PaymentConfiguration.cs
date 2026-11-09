using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;
using TapAndGo.Domain.Entities;
using TapAndGo.Infrastructure.Identity;

namespace TapAndGo.Infrastructure.Persistence
{
    public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
    {
        public void Configure (EntityTypeBuilder<Payment> builder)
        {
            builder.Property(p => p.OriginalAmount).HasPrecision(19, 4);
            builder.Property(p => p.DiscountAmount).HasPrecision(19, 4);
            builder.Property(p => p.FinalAmount).HasPrecision(19, 4);
            builder.Property(p => p.AmountInEur).HasPrecision(19, 4);

            builder.Property(p => p.CurrencyCode).HasMaxLength(3).IsFixedLength();

            builder.HasIndex(p => p.IdempotencyKey).IsUnique();

            builder.HasIndex(p => new { p.UserId, p.CreatedAt });

            builder.HasOne(p => p.Merchant).WithMany()
            .HasForeignKey(p => p.MerchantId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(p => p.BankCard).WithMany()
                .HasForeignKey(p => p.BankCardId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(p => p.LoyaltyCard).WithMany()
                .HasForeignKey(p => p.LoyaltyCardId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(p => p.Coupon).WithMany()
                .HasForeignKey(p => p.CouponId).OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
