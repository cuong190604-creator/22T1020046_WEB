using Microsoft.AspNetCore.Authentication.Cookies;
using SV22T1020046.BusinessLayers;
using SV22T1020046.Shop.Appcodes; // Đảm bảo có namespace này

var builder = WebApplication.CreateBuilder(args);

// Cấu hình kết nối DB
string connectionString = builder.Configuration.GetConnectionString("LiteCommerceDB")!;
Configuration.Initialize(connectionString);

builder.Services.AddControllersWithViews();

// Session
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(60);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.Name = ".Shop.Session";
});

// Cookie Authentication
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = ".Shop.Auth";
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromDays(30);
        options.SlidingExpiration = true;
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    });

builder.Services.AddAuthorization();
builder.Services.AddHttpContextAccessor();

var app = builder.Build();

// ============================================================
// ĐOẠN CODE FIX LỖI: Cấu hình ApplicationContext
// ============================================================
var accessor = app.Services.GetRequiredService<IHttpContextAccessor>();
ApplicationContext.Configure(accessor);
// ============================================================

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();