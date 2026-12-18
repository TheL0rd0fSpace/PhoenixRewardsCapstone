using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using PhoenixRewards.Models;
using PhoenixRewards.Services;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("PhoenixRewardsProductContext") ?? throw new InvalidOperationException("Connection string 'PhoenixRewardsProductContext' not found.");

builder.Services.AddDbContext<PhoenixRewardsProductContext>(options => options.UseSqlite(connectionString));
builder.Services.AddScoped<CheckoutService>();
builder.Services.AddMemoryCache();
builder.Services.AddSingleton<SimulatedPurchaseStore>();
builder.Services
    .AddIdentity<IdentityUser, IdentityRole>()
    .AddEntityFrameworkStores<PhoenixRewardsProductContext>()
    .AddDefaultTokenProviders();
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Login";
    options.AccessDeniedPath = "/Login";
    options.ExpireTimeSpan = TimeSpan.FromSeconds(30);
    options.SlidingExpiration = true;
});
builder.Services.AddAuthorization();
builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizeFolder("/");
    options.Conventions.AllowAnonymousToPage("/Login");
    options.Conventions.AllowAnonymousToPage("/Error");
});

var app = builder.Build();

//Seed the database
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<PhoenixRewardsProductContext>();
    context.Database.Migrate();
    SeedData.Initialize(services);
}

if (app.Environment.IsDevelopment())
{
    await using var scope = app.Services.CreateAsyncScope();
    await DevelopmentEmployeeSeeder.InitializeAsync(scope.ServiceProvider, app.Configuration);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
