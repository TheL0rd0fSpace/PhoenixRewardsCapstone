using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PhoenixRewards.Models;
using PhoenixRewards.Services;

namespace PhoenixRewards.Pages;

public class ClaimRewardModel(
    PhoenixRewardsProductContext context,
    CheckoutService checkoutService,
    SimulatedPurchaseStore purchaseStore) : PageModel
{
    [BindProperty(SupportsGet = true)]
    public int CustomerId { get; set; }

    [BindProperty]
    public string PurchaseToken { get; set; } = string.Empty;

    [BindProperty]
    public bool RedeemReward { get; set; }

    public Customer? Customer { get; private set; }

    public SimulatedPurchase? Purchase { get; private set; }

    public bool CanRedeemReward =>
        Customer is not null
        && Purchase is not null
        && RewardTransactionCalculator.CanRedeemReward(
            Customer.EligibleBalance,
            Purchase.EligibleAmount);

    public decimal EligibleBalanceIfDeclined =>
        CalculateReward(redeemReward: false).EligibleBalanceAfter;

    public decimal EligibleBalanceIfAccepted =>
        CalculateReward(redeemReward: true).EligibleBalanceAfter;

    public decimal TotalAmountIfAccepted =>
        CalculateReward(redeemReward: true).TotalAmountAfterDiscount;

    public async Task<IActionResult> OnGetAsync(int customerId)
    {
        CustomerId = customerId;
        if (!await LoadCustomerAsync())
        {
            return NotFound();
        }

        await CreatePurchaseAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!await LoadCustomerAsync())
        {
            return NotFound();
        }

        if (!purchaseStore.TryGet(PurchaseToken, CustomerId, out var pendingPurchase)
            || pendingPurchase is null)
        {
            ModelState.AddModelError(
                string.Empty,
                "This simulated purchase expired or is no longer available. Review the new purchase before completing checkout.");
            ModelState.Remove(nameof(PurchaseToken));
            ModelState.Remove(nameof(RedeemReward));
            RedeemReward = false;
            await CreatePurchaseAsync();
            return Page();
        }

        Purchase = pendingPurchase;
        if (RedeemReward && !CanRedeemReward)
        {
            ModelState.AddModelError(
                string.Empty,
                "A reward can only be used when the customer's eligible balance is at least $100 and eligible purchases total at least $15.");
            return Page();
        }

        if (!purchaseStore.TryConsume(PurchaseToken, CustomerId, out _))
        {
            ModelState.AddModelError(
                string.Empty,
                "This simulated purchase is no longer available. Review a new purchase before completing checkout.");
            ModelState.Remove(nameof(PurchaseToken));
            ModelState.Remove(nameof(RedeemReward));
            RedeemReward = false;
            await CreatePurchaseAsync();
            return Page();
        }

        var completedCheckout = await checkoutService.CompleteAsync(
            CustomerId,
            Purchase.EligibleAmount,
            Purchase.TotalAmount,
            RedeemReward);

        return RedirectToPage(
            "/CheckoutConfirmation",
            new { transactionId = completedCheckout.Transaction.Id });
    }

    private async Task<bool> LoadCustomerAsync()
    {
        Customer = await context.Customer
            .AsNoTracking()
            .SingleOrDefaultAsync(customer => customer.Id == CustomerId);

        return Customer is not null;
    }

    private async Task CreatePurchaseAsync()
    {
        var products = await context.Product
            .AsNoTracking()
            .Where(product => product.QuantityInStock > 0)
            .ToListAsync();

        if (products.Count == 0)
        {
            ModelState.AddModelError(string.Empty, "There are no in-stock products available to simulate a purchase.");
            return;
        }

        Purchase = purchaseStore.Create(CustomerId, products);
        PurchaseToken = Purchase.Token;
    }

    private RewardCalculation CalculateReward(bool redeemReward)
    {
        if (Customer is null || Purchase is null)
        {
            throw new InvalidOperationException("A customer and purchase must be loaded before calculating rewards.");
        }

        return RewardTransactionCalculator.Calculate(
            Customer.EligibleBalance,
            Purchase.EligibleAmount,
            Purchase.TotalAmount,
            redeemReward);
    }
}
