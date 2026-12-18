using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PhoenixRewards.Models;

namespace PhoenixRewards.Pages;

public class CheckoutConfirmationModel(PhoenixRewardsProductContext context) : PageModel
{
    public PurchaseTransaction? Transaction { get; private set; }

    public async Task<IActionResult> OnGetAsync(int transactionId)
    {
        if (transactionId <= 0)
        {
            return NotFound();
        }

        Transaction = await context.PurchaseTransaction
            .AsNoTracking()
            .Include(transaction => transaction.Customer)
            .SingleOrDefaultAsync(transaction => transaction.Id == transactionId);

        return Transaction is null ? NotFound() : Page();
    }
}
