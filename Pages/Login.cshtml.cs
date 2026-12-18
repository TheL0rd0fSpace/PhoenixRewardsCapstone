using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace PhoenixRewards.Pages;

[AllowAnonymous]
public class LoginModel(SignInManager<IdentityUser> signInManager) : PageModel
{
    [BindProperty]
    public InputModel Input { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string? ReturnUrl { get; set; }

    public void OnGet(string? returnUrl = null)
    {
        ReturnUrl = GetReturnUrlOrDefault(returnUrl);
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var result = await signInManager.PasswordSignInAsync(
            Input.Username,
            Input.Password,
            Input.RememberMe,
            lockoutOnFailure: true);

        if (result.Succeeded)
        {
            return LocalRedirect(GetReturnUrlOrDefault(ReturnUrl));
        }

        ModelState.AddModelError(
            string.Empty,
            result.IsLockedOut
                ? "This account is temporarily locked. Try again later."
                : "Invalid username or password.");

        return Page();
    }

    private string GetReturnUrlOrDefault(string? returnUrl)
    {
        if (!Url.IsLocalUrl(returnUrl) || IsHomePageReturnUrl(returnUrl!))
        {
            return Url.Content("~/CustomerSearch");
        }

        return returnUrl!;
    }

    private static bool IsHomePageReturnUrl(string returnUrl)
    {
        var path = returnUrl.Split('?', '#')[0];
        return path == "/"
            || path == "~/"
            || string.Equals(path, "/Index", StringComparison.OrdinalIgnoreCase)
            || string.Equals(path, "~/Index", StringComparison.OrdinalIgnoreCase);
    }

    public sealed class InputModel
    {
        [Required]
        [Display(Name = "Username")]
        public string Username { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Remember Me")]
        public bool RememberMe { get; set; }
    }
}