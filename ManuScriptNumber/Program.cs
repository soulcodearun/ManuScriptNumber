using ManuScriptNumber.Services;
using ManuScriptNumber.Models;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using static ManuScriptNumber.Controllers.CommunicationRequestController;

var builder = WebApplication.CreateBuilder(args);
// Register your EmailService
builder.Services.AddDbContext<PublicationContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("PublicationConnectionString"))
.EnableSensitiveDataLogging());
builder.Services.AddSingleton<IEmailService, EmailService>();
builder.Services.AddScoped<IEmailService, EmailService>();

// ? Add cookie authentication
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Login/Index";          // Redirect here if not logged in
        options.LogoutPath = "/Login/Logout";        // Logout endpoint
        options.AccessDeniedPath = "/Home/AccessDenied"; // Optional
        options.ExpireTimeSpan = TimeSpan.FromHours(1);  // Session timeout
        options.SlidingExpiration = true;            // Extend session on activity
    });

// ? Add session (you’re using Session.SetString)
builder.Services.AddSession();
// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();        
app.UseAuthentication();
app.UseAuthorization();
app.Use(async (context, next) =>
{
    context.Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
    context.Response.Headers["Pragma"] = "no-cache";
    context.Response.Headers["Expires"] = "0";

    await next();
});
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
