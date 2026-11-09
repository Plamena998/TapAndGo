using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;
using TapAndGo.Domain.Entities;
using TapAndGo.Infrastructure.Identity;

namespace TapAndGo.Infrastructure.Persistence
{
    public class BankCardConfiguration : IEntityTypeConfiguration<BankCard>
    {
        public void Configure(EntityTypeBuilder<BankCard> builder)
        {
            //Last4: точно 4 символа (HasMaxLength(4).IsFixedLength()). HolderName: макс. 100. Индекс по UserId
            builder.Property(p => p.Last4).HasMaxLength(4).IsFixedLength();
            builder.Property(p => p.HolderName).HasMaxLength(100);

            builder.HasIndex(p => p.UserId);

            builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
