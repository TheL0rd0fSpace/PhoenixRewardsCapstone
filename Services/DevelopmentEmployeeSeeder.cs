using Microsoft.AspNetCore.Identity;

namespace PhoenixRewards.Services;

public static class DevelopmentEmployeeSeeder
{
    public static async Task InitializeAsync(IServiceProvider services, IConfiguration configuration)
    {
        var logger = services.GetRequiredService<ILoggerFactory>()
            .CreateLogger(nameof(DevelopmentEmployeeSeeder));
        var username = configuration["EmployeeAccount:UserName"];
        var password = configuration["EmployeeAccount:Password"];

        if (string.IsNullOrWhiteSpace(username) && string.IsNullOrWhiteSpace(password))
        {
            logger.LogInformation(
                "No development employee account configured. Set EmployeeAccount:UserName and EmployeeAccount:Password using user secrets to enable sign-in.");
            return;
        }

        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException(
                "Both EmployeeAccount:UserName and EmployeeAccount:Password must be configured to seed a development employee.");
        }

        var userManager = services.GetRequiredService<UserManager<IdentityUser>>();
        var existingUser = await userManager.FindByNameAsync(username);
        if (existingUser is not null)
        {
            return;
        }

        var result = await userManager.CreateAsync(
            new IdentityUser
            {
                UserName = username,
                LockoutEnabled = true
            },
            password);

        if (!result.Succeeded)
        {
            var errors = string.Join("; ", result.Errors.Select(error => $"{error.Code}: {error.Description}"));
            throw new InvalidOperationException($"Could not create the development employee account: {errors}");
        }

        logger.LogInformation("Created the configured development employee account.");
    }
}
