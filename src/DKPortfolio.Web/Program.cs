using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;
using DKPortfolio.Web.Components;
using DKPortfolio.Web.Data;
using DKPortfolio.Web.Services;

var builder = WebApplication.CreateBuilder(args);

// ── Razor / Blazor ────────────────────────────────────────────────────────────
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents(o => o.DetailedErrors = builder.Environment.IsDevelopment());

// ── Database ──────────────────────────────────────────────────────────────────
// A factory (not a scoped context): admin pages share one long-lived circuit, so every
// operation gets its own short-lived context instead of a stale, shared tracked one.
builder.Services.AddDbContextFactory<ApplicationDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")
            ?? "Data Source=portfolio.db"));

// ── Authentication ────────────────────────────────────────────────────────────
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/admin/login";
        options.LogoutPath = "/admin/logout";
        options.AccessDeniedPath = "/admin/login";
        options.ExpireTimeSpan = TimeSpan.FromHours(12);
        options.SlidingExpiration = true;
        options.Cookie.Name = "dk.auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Strict;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest; // Secure automatically over HTTPS
    });

builder.Services.AddAuthorization();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddHttpContextAccessor();

// ── Brute-force protection for the login endpoint ─────────────────────────────
builder.Services.AddRateLimiter(o =>
{
    o.AddPolicy("login", ctx => RateLimitPartition.GetFixedWindowLimiter(
        ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = 5,
            Window = TimeSpan.FromMinutes(1),
            QueueLimit = 0
        }));
    o.OnRejected = (ctx, _) =>
    {
        ctx.HttpContext.Response.Redirect("/admin/login?error=2");
        return ValueTask.CompletedTask;
    };
});

builder.Services.Configure<ForwardedHeadersOptions>(o =>
    o.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto);

// ── Application services ──────────────────────────────────────────────────────
builder.Services.AddScoped<ICollectionService, CollectionService>();
builder.Services.AddScoped<IContentService, ContentService>();
builder.Services.AddScoped<ImageUploadService>();
builder.Services.AddScoped<ToastService>();

var app = builder.Build();

// ── Refuse to start with missing / weak admin credentials ─────────────────────
var adminUser = app.Configuration["Admin:Username"];
var adminPass = app.Configuration["Admin:Password"];
if (string.IsNullOrWhiteSpace(adminUser) || string.IsNullOrEmpty(adminPass))
    throw new InvalidOperationException("Admin:Username and Admin:Password must be configured.");
if (!app.Environment.IsDevelopment() && (adminPass.Length < 12 || adminPass.StartsWith("changeme", StringComparison.OrdinalIgnoreCase)))
    throw new InvalidOperationException(
        "Admin:Password is too weak for a non-Development environment (min. 12 characters, not the placeholder). " +
        "Set it with the Admin__Password environment variable.");

// ── Database init ─────────────────────────────────────────────────────────────
using (var scope = app.Services.CreateScope())
{
    var factory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<ApplicationDbContext>>();
    await using var db = await factory.CreateDbContextAsync();
    db.Database.EnsureCreated();
    await DataSeeder.SeedAsync(db);
}

// ── Pipeline ──────────────────────────────────────────────────────────────────
app.UseForwardedHeaders();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // Only force HTTPS when the host actually terminates it (Security:RequireHttps=true).
    if (app.Configuration.GetValue<bool>("Security:RequireHttps"))
    {
        app.UseHsts();
        app.UseHttpsRedirection();
    }
}

const string csp =
    "default-src 'self'; " +
    "script-src 'self'; " +
    "style-src 'self' 'unsafe-inline' https://fonts.googleapis.com; " +
    "font-src 'self' https://fonts.gstatic.com; " +
    "img-src 'self' data: blob: https://images.unsplash.com; " +
    "connect-src 'self' ws: wss:; " +
    "object-src 'none'; base-uri 'self'; form-action 'self'; frame-ancestors 'none'";

app.Use(async (ctx, next) =>
{
    var h = ctx.Response.Headers;
    h["X-Content-Type-Options"] = "nosniff";
    h["X-Frame-Options"] = "DENY";
    h["Referrer-Policy"] = "strict-origin-when-cross-origin";
    h["Permissions-Policy"] = "camera=(), microphone=(), geolocation=(), payment=()";
    h["Content-Security-Policy"] = csp;
    await next();
});

app.UseStaticFiles(new StaticFileOptions
{
    OnPrepareResponse = ctx =>
    {
        // Uploaded files have unguessable GUID names and never change → cache hard.
        // App css/js are revalidated (cheap ETag check) so edits show up immediately.
        ctx.Context.Response.Headers.CacheControl =
            ctx.Context.Request.Path.StartsWithSegments("/uploads")
                ? "public, max-age=2592000, immutable"
                : "no-cache";
    }
});

app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

// Keep unauthenticated visitors away from admin pages entirely (no prerendered admin markup).
app.Use(async (ctx, next) =>
{
    var path = ctx.Request.Path;
    if (path.StartsWithSegments("/admin")
        && !path.StartsWithSegments("/admin/login")
        && !path.StartsWithSegments("/admin/do-login")
        && !path.StartsWithSegments("/admin/do-logout")
        && ctx.User.Identity?.IsAuthenticated != true)
    {
        var back = Uri.EscapeDataString(path + ctx.Request.QueryString);
        ctx.Response.Redirect($"/admin/login?returnUrl={back}");
        return;
    }
    await next();
});

app.UseAntiforgery();

// ── Admin auth endpoints ──────────────────────────────────────────────────────
static bool SecretEquals(string a, string b) =>
    CryptographicOperations.FixedTimeEquals(
        SHA256.HashData(Encoding.UTF8.GetBytes(a)),
        SHA256.HashData(Encoding.UTF8.GetBytes(b)));

// Only same-site relative paths under /admin are accepted as post-login targets.
static string SafeReturnUrl(string? url) =>
    !string.IsNullOrEmpty(url)
    && url.StartsWith("/admin", StringComparison.Ordinal)
    && !url.StartsWith("/admin/login", StringComparison.Ordinal)
    && !url.Contains('\\') && !url.Contains("//")
        ? url
        : "/admin";

app.MapPost("/admin/do-login", async (HttpContext context, IConfiguration config, IAntiforgery antiforgery, ILogger<Program> log) =>
{
    try { await antiforgery.ValidateRequestAsync(context); }
    catch (AntiforgeryValidationException) { return Results.Redirect("/admin/login?error=1"); }

    var form = await context.Request.ReadFormAsync();
    var username  = form["username"].ToString();
    var password  = form["password"].ToString();
    var returnUrl = form["returnUrl"].ToString();

    // Evaluate both comparisons (no short-circuit) so timing doesn't reveal which was wrong.
    var userOk = SecretEquals(username, config["Admin:Username"]!);
    var passOk = SecretEquals(password, config["Admin:Password"]!);

    if (userOk & passOk)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.Name, username),
            new Claim(ClaimTypes.Role, "Admin")
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await context.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
        log.LogInformation("Admin login succeeded from {Ip}", context.Connection.RemoteIpAddress);
        return Results.Redirect(SafeReturnUrl(returnUrl));
    }

    log.LogWarning("Failed admin login from {Ip}", context.Connection.RemoteIpAddress);
    return Results.Redirect("/admin/login?error=1");
}).RequireRateLimiting("login");

// Logout is a same-origin POST; the SameSite=Strict auth cookie already blocks cross-site forms.
app.MapPost("/admin/do-logout", async (HttpContext context) =>
{
    await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    return Results.Redirect("/admin/login");
}).DisableAntiforgery();

// ── Blazor ────────────────────────────────────────────────────────────────────
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
