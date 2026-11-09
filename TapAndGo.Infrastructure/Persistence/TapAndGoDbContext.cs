using Microsoft.EntityFrameworkCore;
using TapAndGo.Domain.Entities;

namespace TapAndGo.Infrastructure.Persistence;

public class TapAndGoDbContext : DbContext
{
    public TapAndGoDbContext(DbContextOptions<TapAndGoDbContext> options) : base(options) { }

    public DbSet<Merchant> Merchants => Set<Merchant>();
    public DbSet<BankCard> BankCards => Set<BankCard>();
    public DbSet<LoyaltyCard> LoyaltyCards => Set<LoyaltyCard>();
    public DbSet<Coupon> Coupons => Set<Coupon>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<PaymentToken> PaymentTokens => Set<PaymentToken>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(TapAndGoDbContext).Assembly);
    }
}