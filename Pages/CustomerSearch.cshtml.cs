using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PhoenixRewards.Models;

namespace PhoenixRewards.Pages;

public class CustomerSearchModel(PhoenixRewardsProductContext context) : PageModel
{
    private const int MaximumResults = 100;
    private const string SearchRequiredMessage = "Enter at least one customer detail to search.";

    [BindProperty]
    public string? LastName { get; set; }

    [BindProperty]
    public string? FirstName { get; set; }

    [BindProperty]
    public string? Email { get; set; }

    [BindProperty]
    public string? PhoneNumber { get; set; }

    public IReadOnlyList<Customer> Results { get; private set; } = [];

    public bool HasSearched { get; private set; }

    public bool HasMoreResults { get; private set; }

    public async Task<IActionResult> OnPostSearchAsync()
    {
        if (!HasSearchCriteria())
        {
            ModelState.AddModelError(string.Empty, SearchRequiredMessage);
            return Page();
        }

        HasSearched = true;
        await LoadResultsAsync(BuildSearchQuery());

        return Page();
    }

    public async Task<IActionResult> OnPostSelectAsync(int customerId)
    {
        if (!HasSearchCriteria())
        {
            ModelState.AddModelError(string.Empty, SearchRequiredMessage);
            return Page();
        }

        var customerMatchesSearch = await BuildSearchQuery()
            .AnyAsync(customer => customer.Id == customerId);
        if (!customerMatchesSearch)
        {
            return NotFound();
        }

        return RedirectToPage("/ClaimReward", new { customerId });
    }

    private async Task LoadResultsAsync(IQueryable<Customer> query)
    {
        var matches = await query
            .OrderBy(customer => customer.LastName)
            .ThenBy(customer => customer.FirstName)
            .Take(MaximumResults + 1)
            .ToListAsync();

        HasMoreResults = matches.Count > MaximumResults;
        Results = matches.Take(MaximumResults).ToList();
    }

    private bool HasSearchCriteria() =>
        !string.IsNullOrWhiteSpace(LastName)
        || !string.IsNullOrWhiteSpace(FirstName)
        || !string.IsNullOrWhiteSpace(Email)
        || !string.IsNullOrWhiteSpace(PhoneNumber);

    private IQueryable<Customer> BuildSearchQuery()
    {
        IQueryable<Customer> query = context.Customer.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(LastName))
        {
            var pattern = ToLikePattern(LastName);
            query = query.Where(customer => EF.Functions.Like(customer.LastName, pattern, "\\"));
        }

        if (!string.IsNullOrWhiteSpace(FirstName))
        {
            var pattern = ToLikePattern(FirstName);
            query = query.Where(customer => EF.Functions.Like(customer.FirstName, pattern, "\\"));
        }

        if (!string.IsNullOrWhiteSpace(Email))
        {
            var pattern = ToLikePattern(Email);
            query = query.Where(customer => customer.Email != null
                && EF.Functions.Like(customer.Email, pattern, "\\"));
        }

        if (!string.IsNullOrWhiteSpace(PhoneNumber))
        {
            var pattern = ToLikePattern(PhoneNumber);
            query = query.Where(customer => customer.PhoneNumber != null
                && EF.Functions.Like(customer.PhoneNumber, pattern, "\\"));
        }

        return query;
    }

    private static string ToLikePattern(string value)
    {
        var escapedValue = value.Trim()
            .Replace("\\", "\\\\", StringComparison.Ordinal)
            .Replace("%", "\\%", StringComparison.Ordinal)
            .Replace("_", "\\_", StringComparison.Ordinal);

        return $"%{escapedValue}%";
    }
}
