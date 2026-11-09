using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;
using TapAndGo.Domain.Entities;
using TapAndGo.Infrastructure.Identity;

namespace TapAndGo.Infrastructure.Persistence
{
    public class PaymentTokenConfiguration : IEntityTypeConfiguration<PaymentToken>
    {
        public void Configure(EntityTypeBuilder<PaymentToken> builder)
        {
            //Token: макс. 64, уникален индекс
            builder.Property(p => p.Token).HasMaxLength(64);
            builder.HasIndex(p => p.Token).IsUnique();

            builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
