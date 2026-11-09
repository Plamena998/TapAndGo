using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;
using TapAndGo.Domain.Entities;
using TapAndGo.Infrastructure.Identity;

namespace TapAndGo.Infrastructure.Persistence
{
    public class LoyaltyCardConfiguration : IEntityTypeConfiguration<LoyaltyCard>
    {
        public void Configure(EntityTypeBuilder<LoyaltyCard> builder)
        {
            builder.Property(p => p.CardNumber).HasMaxLength(50);

            builder.HasOne(m => m.Merchant).WithMany(l => l.LoyaltyCards).OnDelete(DeleteBehavior.Restrict);
            builder.HasIndex(u => new { u.UserId, u.MerchantId }).IsUnique();

            builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
