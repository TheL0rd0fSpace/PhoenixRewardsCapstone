# PhoenixRewards

PhoenixRewards is an ASP.NET Core Razor Pages application using SQLite and Entity Framework Core.

## Set up a local employee account

The app uses ASP.NET Core Identity. Public employee registration is not enabled. In Development, the app can create one local employee account from .NET user secrets.

From the workspace root, set a username and your own strong password:

```powershell
dotnet user-secrets set "EmployeeAccount:UserName" "employee" --project .\PhoenixRewards\PhoenixRewards.csproj
dotnet user-secrets set "EmployeeAccount:Password" "REPLACE_WITH_YOUR_OWN_STRONG_PASSWORD" --project .\PhoenixRewards\PhoenixRewards.csproj
```

Replace the password placeholder with a private password that meets ASP.NET Core Identity's password requirements. Do not put a real password in `appsettings.json` or source control. User secrets are for local development, not production credential storage.

Run the app:

```powershell
dotnet run --project .\PhoenixRewards\PhoenixRewards.csproj
```

Open the URL printed in the terminal and sign in at `/Login`. On startup, the app applies pending EF Core migrations. In Development, it creates the configured employee account if that username does not already exist. If the account is already present, changing the user-secret password does not reset the stored password.

All Razor Pages require an authenticated employee except the Login and Error pages. There is no public registration page.

Employee authentication expires after 30 seconds without application activity. Requests made while using the app renew the timeout. If a page is left open past the timeout, the employee is redirected to sign in on their next request.

## Find a customer

After signing in, the app opens Customer Search. Search using at least one of last name, first name, email, or phone number; multiple details narrow the results because all entered details must match. Matching is partial and case-insensitive.

The seeded sample customers are Sample Customer (starting eligible balance $180) and Zero Balance Customer (starting eligible balance $0). Seed data is added only when each sample email is missing; existing balances are not reset on app restart.

Selecting a customer starts checkout with a simulated purchase generated from in-stock sample products. The page shows the eligible subtotal and total, and offers the $15 reward only when the customer's existing balance is at least $100 and eligible goods total at least $15. Completing checkout updates the customer's balance and saves the aggregate transaction amounts; simulated product line items are not saved. A pending simulation expires after five minutes.

## Run tests

From the workspace root:

```powershell
dotnet test .\PhoenixRewards.Tests\PhoenixRewards.Tests.csproj
```
