using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.RateLimiting;
using MySite.Core.Abstract;
using MySite.Core.Extensions;
using MySite.DataProvider.Extensions;
using MySite.UI.Abstract;
using MySite.UI.Concrete;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(options =>
{
    // Doğrulamayı FluentValidation yapıyor; MVC'nin "string boş olamaz" şeklindeki
    // otomatik [Required] kontrolünü kapatıyoruz ki aynı hata iki kez çıkmasın.
    options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
});

// ---- Katman kayıtları (Dependency Injection) ----
// UI, Entity Framework'ü veya SQL'i doğrudan bilmez: sadece katmanların kayıt metotlarını çağırır.
var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException("appsettings.json içinde 'ConnectionStrings:Default' bulunamadı.");

builder.Services.AddDataProvider(connectionString); // DbContext + RepositoryFactory
builder.Services.AddCoreServices();                 // Servisler + FluentValidation validator'ları
builder.Services.AddScoped<ICookieAuthService, CookieAuthService>();

// ---- Admin paneli girişi: Cookie Authentication ----
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Admin/Auth/Login";
        options.LogoutPath = "/Admin/Auth/Logout";
        options.AccessDeniedPath = "/Admin/Auth/Login";
        options.Cookie.Name = "MySite.Admin";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    });

// ---- Kaba kuvvet (brute-force) koruması: Giriş sayfası için IP başına dakikada en fazla 5 deneme ----
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("login", httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 5,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0
            }));
});

var app = builder.Build();

// ---- Veritabanı: migration'ları uygula + ilk admin kullanıcısını oluştur ----
app.Services.ApplyDatabaseMigrations();
using (var scope = app.Services.CreateScope())
{
    var auth = scope.ServiceProvider.GetRequiredService<IAuthService>();
    auth.EnsureDefaultAdmin(
        app.Configuration["AdminSeed:UserName"] ?? "admin",
        app.Configuration["AdminSeed:Password"] ?? "Admin123!");
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

// ---- Temel HTTP güvenlik başlıkları + hassas dosyalara erişim engeli ----
app.Use(async (context, next) =>
{
    var path = context.Request.Path.Value ?? string.Empty;
    if (path.EndsWith(".json", StringComparison.OrdinalIgnoreCase) ||
        path.EndsWith(".config", StringComparison.OrdinalIgnoreCase) ||
        path.EndsWith(".dll", StringComparison.OrdinalIgnoreCase) ||
        path.EndsWith(".pdb", StringComparison.OrdinalIgnoreCase) ||
        path.EndsWith(".zip", StringComparison.OrdinalIgnoreCase))
    {
        context.Response.StatusCode = StatusCodes.Status404NotFound;
        return;
    }

    context.Response.Headers["X-Content-Type-Options"] = "nosniff";
    context.Response.Headers["X-Frame-Options"] = "DENY";
    context.Response.Headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
    context.Response.Headers["Permissions-Policy"] = "camera=(), microphone=(), geolocation=()";
    await next();
});

app.UseStaticFiles();
app.UseStatusCodePagesWithReExecute("/Home/Error", "?statusCode={0}");

app.UseRouting();
app.UseRateLimiter();

app.UseAuthentication();
app.UseAuthorization();

// Admin alanı: /Admin -> Dashboard
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
