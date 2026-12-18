using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using PhoenixRewards.Models;

public class PhoenixRewardsProductContext(DbContextOptions<PhoenixRewardsProductContext> options)
    : IdentityDbContext<IdentityUser>(options)
{
    public DbSet<Product> Product { get; set; } = default!;
    public DbSet<Customer> Customer { get; set; } = default!;
    public DbSet<PurchaseTransaction> PurchaseTransaction { get; set; } = default!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Customer>()
            .Property(customer => customer.EligibleBalance)
            .HasPrecision(12, 2);

        modelBuilder.Entity<PurchaseTransaction>()
            .Property(transaction => transaction.EligibleAmount)
            .HasPrecision(12, 2);

        modelBuilder.Entity<PurchaseTransaction>()
            .Property(transaction => transaction.TotalAmount)
            .HasPrecision(12, 2);

        modelBuilder.Entity<PurchaseTransaction>()
            .Property(transaction => transaction.RewardDiscountAmount)
            .HasPrecision(12, 2);

        modelBuilder.Entity<PurchaseTransaction>()
            .HasOne(transaction => transaction.Customer)
            .WithMany(customer => customer.PurchaseTransactions)
            .HasForeignKey(transaction => transaction.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
