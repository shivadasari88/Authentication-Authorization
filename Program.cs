using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Authentication_Authorization.Students;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<Authentication_AuthorizationContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Authentication_AuthorizationContext") ?? throw new InvalidOperationException("Connection string 'Authentication_AuthorizationContext' not found.")));

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login"; // Redirect unauthenticated users here
        options.AccessDeniedPath = "/Account/AccessDenied"; // Redirect unauthorized users here
        options.ExpireTimeSpan = TimeSpan.FromMinutes(30); // Cookie expiration time
        options.SlidingExpiration = true; // Renew cookie on activity
    });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
