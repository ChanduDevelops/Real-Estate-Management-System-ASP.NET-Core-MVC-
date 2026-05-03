using CapstoneEONHousing.Data;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();


builder.Services.AddDbContext<EonHousingDbContext>(options =>
       options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";  // Redirect to Login if user is not authenticated
        options.LogoutPath = "/Account/Logout";  // Redirect after Logout
        options.AccessDeniedPath = "/Account/AccessDenied";  // Redirect if user is unauthorized
    });


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();  // Required for Login to Work
app.UseAuthorization();

// 6. Define default route based on role
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.MapControllerRoute(
    name: "admin",
    pattern: "admin/{action=Index}/{id?}",
    defaults: new { controller = "Admin", action = "Index" });

app.MapControllerRoute(
    name: "seller",
    pattern: "seller/{action=Index}/{id?}",
    defaults: new { controller = "Seller", action = "Index" });

app.MapControllerRoute(
    name: "buyer",
    pattern: "buyer/{action=SearchProperty}/{id?}",
    defaults: new { controller = "Buyer", action = "SearchProperty" });

app.Run();
