// =============================================================
// PublishCore Lite — Program.cs
//
// Application entry point. Configures:
//   - Dependency Injection (services and repositories)
//   - Settings binding from appsettings.json
//   - Razor Pages middleware
//   - Privacy-respecting HTTP headers
// =============================================================

using PublishCoreLite.Application.Services;
using PublishCoreLite.Domain.Entities;
using PublishCoreLite.Domain.Interfaces;
using PublishCoreLite.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
    Args = args,
    WebRootPath = "Web/wwwroot"   // ← conserta o CSS
});

// =============================================================
// 1. Configuration — bind SiteSettings from appsettings.json
//    Access in Razor Pages via IOptions<SiteSettings>
// =============================================================
builder.Services.Configure<SiteSettings>(
    builder.Configuration.GetSection("Site"));

// =============================================================
// 2. Infrastructure — register the data repository
//
//    SWAP DATA SOURCE HERE:
//    Replace JsonBlogPostRepository with SqliteBlogPostRepository
//    (or any other IBlogPostRepository implementation) to change
//    the data source without touching any other layer.
// =============================================================
builder.Services.AddSingleton<IBlogPostRepository, JsonBlogPostRepository>();

// =============================================================
// 3. Application — register application services
//    Scoped lifetime: new instance per HTTP request
// =============================================================
builder.Services.AddScoped<BlogPostService>();

// =============================================================
// 4. Web — Razor Pages
// =============================================================
builder.Services.AddRazorPages()
    .WithRazorPagesRoot("/Web/Pages");   // ← conserta o 404
// =============================================================
// 5. Response compression (optional, adds no external deps)
// =============================================================
builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
});

var app = builder.Build();

// =============================================================
// 6. HTTP Pipeline
// =============================================================
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseResponseCompression();
app.UseStaticFiles();

// =============================================================
// 7. Privacy-first HTTP Headers
//    These headers are added to every response to improve
//    security and signal privacy intent to browsers.
// =============================================================
app.Use(async (context, next) =>
{
    var headers = context.Response.Headers;

    // Prevent iframe embedding (clickjacking protection)
    headers["X-Frame-Options"] = "SAMEORIGIN";

    // Block MIME type sniffing
    headers["X-Content-Type-Options"] = "nosniff";

    // Control referrer information — send no referrer to external sites
    headers["Referrer-Policy"] = "no-referrer";

    // Permissions Policy — disable browser features we don't use
    headers["Permissions-Policy"] = "camera=(), microphone=(), geolocation=(), interest-cohort=()";

    await next();
});

app.UseRouting();
app.MapRazorPages();

app.Run();
