using ClinicSystem.Data;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

// Find the project folder (the one that holds wwwroot), even when the app is
// started from the bin folder or by double-clicking the .exe.
var contentRoot = Directory.GetCurrentDirectory();
if (!Directory.Exists(Path.Combine(contentRoot, "wwwroot")))
{
    var dir = new DirectoryInfo(AppContext.BaseDirectory);
    while (dir != null && !File.Exists(Path.Combine(dir.FullName, "ClinicSystem.csproj")))
        dir = dir.Parent;
    if (dir != null) contentRoot = dir.FullName;
}

var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
    Args = args,
    ContentRootPath = contentRoot
});

builder.Services.AddControllersWithViews();

// MySQL database through Entity Framework Core
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? builder.Configuration.GetSection("ConnectionStrings").GetChildren().FirstOrDefault()?.Value
    ?? throw new InvalidOperationException("No connection string found in appsettings.json.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(
        connectionString,
        ServerVersion.AutoDetect(connectionString)
    ));

// Data access used by the controllers (scoped, because the DbContext is scoped)
builder.Services.AddScoped<ClinicStore>();

// Cookie authentication for the Login page
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
    });

var app = builder.Build();

// Add the sample doctors, patients, logins and appointments if the tables are empty
using (var scope = app.Services.CreateScope())
{
    try
    {
        DbSeeder.Seed(scope.ServiceProvider.GetRequiredService<ApplicationDbContext>());
    }
    catch (Exception ex)
    {
        // Usually means the tables don't exist yet: run Update-Database first.
        app.Logger.LogError(ex, "Could not seed the database. Did you run Update-Database?");
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Open the site in the default browser as soon as the server has started
app.Lifetime.ApplicationStarted.Register(() =>
{
    try
    {
        var url = (app.Urls.FirstOrDefault() ?? "http://localhost:5080")
            .Replace("[::]", "localhost")
            .Replace("0.0.0.0", "localhost");

        System.Diagnostics.Process.Start(
            new System.Diagnostics.ProcessStartInfo(url) { UseShellExecute = true });
    }
    catch
    {
        // If the browser can't be opened, just open the address manually.
    }
});

app.Run();