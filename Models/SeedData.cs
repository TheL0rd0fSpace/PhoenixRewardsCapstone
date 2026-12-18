using Microsoft.EntityFrameworkCore;

namespace PhoenixRewards.Models;

public static class SeedData
{
    public static void Initialize(IServiceProvider serviceProvider)
    {
        using (var context = new PhoenixRewardsProductContext(
            serviceProvider.GetRequiredService<
            DbContextOptions<PhoenixRewardsProductContext>>()))
        {
            if (context == null || context.Product == null)
            {
                throw new ArgumentNullException("Null PhoenixRewardsProductContext");
            }

            if (!context.Product.Any())
            {
                context.Product.AddRange(
                    new Product
                    {
                        Name = "Generic CCG Booster Pack",
                        Price = 5.00m,
                        QuantityInStock = 100,
                        IsEligible = false
                    },
                    new Product
                    {
                        Name = "Generic CCG Card Sleeves",
                        Price = 12.99m,
                        QuantityInStock = 100,
                        IsEligible = false
                    },
                    new Product
                    {
                        Name = "Generic Board Game",
                        Price = 20.00m,
                        QuantityInStock = 100,
                        IsEligible = true
                    },
                    new Product
                    {
                        Name = "Classic Board Game",
                        Price = 10.00m,
                        QuantityInStock = 100,
                        IsEligible = true
                    });
            }

            var sampleCustomers = new[]
            {
                new Customer
                {
                    FirstName = "Sample",
                    LastName = "Customer",
                    Email = "sample.customer@example.test",
                    EligibleBalance = 180m
                },
                new Customer
                {
                    FirstName = "Zero Balance",
                    LastName = "Customer",
                    Email = "zero.balance@example.test",
                    PhoneNumber = "555-0100",
                    EligibleBalance = 0m
                }
            };

            foreach (var sampleCustomer in sampleCustomers)
            {
                if (!context.Customer.Any(customer => customer.Email == sampleCustomer.Email))
                {
                    context.Customer.Add(sampleCustomer);
                }
            }

            if (context.ChangeTracker.HasChanges())
            {
                context.SaveChanges();
            }
        }
    }
}