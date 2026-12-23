using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using ThreeHAutoWMS.Data;
using ThreeHAutoWMS.Services;

// Cho phép DateTime.Now / DateTime không có Kind=Utc hoạt động ổn định với PostgreSQL (Npgsql)
AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

var builder = WebApplication.CreateBuilder(args);

// Render / PaaS cung cấp port qua biến môi trường PORT
var port = Environment.GetEnvironmentVariable("PORT");
if (!string.IsNullOrWhiteSpace(port))
{
    builder.WebHost.UseUrls($"http://0.0.0.0:{port}");
}

// Add services to the container.
builder.Services.AddControllersWithViews();

// Hỗ trợ Reverse Proxy (Render, Nginx, Cloudflare...) để nhận đúng HTTPS & IP client
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.KnownIPNetworks.Clear();
    options.KnownProxies.Clear();
});

// Tự động chọn PostgreSQL (khi deploy Render/Neon với DATABASE_URL) hoặc SQL Server (chạy local)
var rawConnection = Environment.GetEnvironmentVariable("DATABASE_URL");
if (string.IsNullOrWhiteSpace(rawConnection))
{
    rawConnection = builder.Configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
}

var isPostgres =
    rawConnection.StartsWith("postgres://", StringComparison.OrdinalIgnoreCase) ||
    rawConnection.StartsWith("postgresql://", StringComparison.OrdinalIgnoreCase) ||
    rawConnection.Contains("Host=", StringComparison.OrdinalIgnoreCase);

builder.Services.AddDbContext<AppDbContext>(options =>
{
    if (isPostgres)
    {
        options.UseNpgsql(NormalizePostgresConnectionString(rawConnection));
    }
    else
    {
        options.UseSqlServer(rawConnection);
    }
});

// Business Services (DI)
builder.Services.AddScoped<IWarehouseService, WarehouseService>();
builder.Services.AddHttpClient<IAiWarehouseService, AiWarehouseService>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(20);
});

// Cookie Authentication (bảo vệ hệ thống quản lý kho nội bộ)
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Auth/Login";
        options.LogoutPath = "/Auth/Logout";
        options.AccessDeniedPath = "/Auth/AccessDenied";
        options.Cookie.Name = "ThreeHAutoWMS.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    });

var app = builder.Build();

// Tự động khởi tạo bảng & Seed dữ liệu mẫu khi khởi động ứng dụng (có thử lại khi kết nối Cloud DB)
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILogger<Program>>();
    var dbContext = services.GetRequiredService<AppDbContext>();

    const int maxAttempts = 3;
    for (var attempt = 1; attempt <= maxAttempts; attempt++)
    {
        try
        {
            await DbInitializer.InitializeAsync(dbContext);
            break;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Lỗi khi khởi tạo CSDL 3HAutoWMS (lần {Attempt}/{MaxAttempts}).", attempt, maxAttempts);
            if (attempt < maxAttempts)
            {
                await Task.Delay(TimeSpan.FromSeconds(3));
            }
        }
    }
}

app.UseForwardedHeaders();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Dashboard/Error");
    app.UseHsts();
}

app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

// Endpoint Health Check cho Render
app.MapGet("/health", () => Results.Ok(new { status = "ok", service = "3HAutoWMS", db = isPostgres ? "PostgreSQL" : "SQL Server" })).AllowAnonymous();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Dashboard}/{action=Index}/{id?}");

app.Run();

static string NormalizePostgresConnectionString(string raw)
{
    var trimmed = raw.Trim();
    if (!trimmed.StartsWith("postgres://", StringComparison.OrdinalIgnoreCase) &&
        !trimmed.StartsWith("postgresql://", StringComparison.OrdinalIgnoreCase))
    {
        return trimmed;
    }

    var uri = new Uri(trimmed);
    var userInfoParts = uri.UserInfo.Split(':', 2);
    var username = userInfoParts.Length > 0 ? Uri.UnescapeDataString(userInfoParts[0]) : string.Empty;
    var password = userInfoParts.Length > 1 ? Uri.UnescapeDataString(userInfoParts[1]) : string.Empty;
    var database = Uri.UnescapeDataString(uri.AbsolutePath.TrimStart('/'));

    var csb = new NpgsqlConnectionStringBuilder
    {
        Host = uri.Host,
        Port = uri.Port > 0 ? uri.Port : 5432,
        Database = database,
        Username = username,
        Password = password,
        SslMode = SslMode.Require
    };

    if (!string.IsNullOrWhiteSpace(uri.Query))
    {
        var query = uri.Query.TrimStart('?');
        foreach (var pair in query.Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            var kv = pair.Split('=', 2);
            if (kv.Length == 2 && kv[0].Equals("sslmode", StringComparison.OrdinalIgnoreCase))
            {
                var mode = Uri.UnescapeDataString(kv[1]).ToLowerInvariant();
                csb.SslMode = mode switch
                {
                    "disable" => SslMode.Disable,
                    "prefer" => SslMode.Prefer,
                    "verify-ca" => SslMode.VerifyCA,
                    "verify-full" => SslMode.VerifyFull,
                    _ => SslMode.Require
                };
            }
        }
    }

    return csb.ConnectionString;
}
