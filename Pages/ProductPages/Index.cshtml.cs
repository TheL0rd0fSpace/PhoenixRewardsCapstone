using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PhoenixRewards.Models;

namespace PhoenixRewards.Pages.ProductPages;

public class IndexModel : PageModel
{
    private readonly PhoenixRewardsProductContext _context;

    public IndexModel(PhoenixRewardsProductContext context)
    {
        _context = context;
    }

    public IList<Product> Product { get; set; } = default!;

    public async Task OnGetAsync()
    {
        Product = await _context.Product.ToListAsync();
    }
}
