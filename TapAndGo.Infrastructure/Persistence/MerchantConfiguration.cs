using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;
using TapAndGo.Domain.Entities;

namespace TapAndGo.Infrastructure.Persistence
{
    public class MerchantConfiguration : IEntityTypeConfiguration<Merchant>
    {
        public void Configure(EntityTypeBuilder<Merchant> builder)
        {
            //Name: задължително, макс. 100 символа, уникален индекс. LoyaltyDiscountPercent: точност (5, 2)
            builder.Property(p => p.Name).HasMaxLength(100);
            builder.HasIndex(p => p.Name).IsUnique();

            builder.Property(p => p.LoyaltyDiscountPercent).HasPrecision(5, 2);
        }
    }
}
