using Microsoft.EntityFrameworkCore;
using PhoenixRewards.Models;

namespace PhoenixRewards.Services;

public sealed record CompletedCheckout(
    PurchaseTransaction Transaction,
    decimal EligibleBalanceAfter,
    decimal TotalAmountAfterDiscount);

public sealed class CheckoutService(PhoenixRewardsProductContext context)
{
    public async Task<CompletedCheckout> CompleteAsync(
        int customerId,
        decimal eligibleAmount,
        decimal totalAmount,
        bool redeemReward)
    {
        var customer = await context.Customer
            .SingleOrDefaultAsync(customer => customer.Id == customerId);

        if (customer is null)
        {
            throw new KeyNotFoundException($"Customer {customerId} was not found.");
        }

        var calculation = RewardTransactionCalculator.Calculate(
            customer.EligibleBalance,
            eligibleAmount,
            totalAmount,
            redeemReward);

        customer.EligibleBalance = calculation.EligibleBalanceAfter;

        var transaction = new PurchaseTransaction
        {
            CustomerId = customer.Id,
            TransactionDateUtc = DateTime.UtcNow,
            EligibleAmount = eligibleAmount,
            TotalAmount = totalAmount,
            RewardDiscountAmount = calculation.RewardDiscountAmount
        };

        context.PurchaseTransaction.Add(transaction);
        await context.SaveChangesAsync();

        return new CompletedCheckout(
            transaction,
            customer.EligibleBalance,
            calculation.TotalAmountAfterDiscount);
    }
}
