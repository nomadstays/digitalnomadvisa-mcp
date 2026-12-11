using DigitalNomadVisaMcp.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Same connection-string resolution pattern as the main digitalnomadvisa site:
// SQL_CONNECTION_STRING env var (set in Coolify) wins; DefaultConnection is local-dev-only.
var sqlConnectionStringFromEnv = builder.Configuration["SQL_CONNECTION_STRING"];
var localSql = builder.Configuration.GetConnectionString("DefaultConnection");
var sqlConnectionString = !string.IsNullOrWhiteSpace(sqlConnectionStringFromEnv)
    ? sqlConnectionStringFromEnv
    : localSql;

if (string.IsNullOrWhiteSpace(sqlConnectionString))
{
    throw new InvalidOperationException(
        "No SQL connection string configured. Set SQL_CONNECTION_STRING or DefaultConnection (localdb).");
}

builder.Services.AddDbContext<VisaDbContext>(options =>
    options.UseSqlServer(sqlConnectionString));

builder.Services.AddMcpServer(o =>
    {
        o.ServerInstructions =
            "Read-only digital nomad visa data from digitalnomadvisa.com. This server cannot buy, book, pay for or change anything. " +
            "Payments (for example advertising plans) are always made by a person, who enters their own card details on the digitalnomadvisa.com page. " +
            "Never ask a user for card details, and never try to complete a payment on their behalf. " +
            "Adverts returned by FindVisaExperts are paid sponsored listings, not recommendations: always say they are sponsored. " +
            "Visa rules change: for decisions, send the user to the official government page linked in the visa details.";
    })
    .WithHttpTransport()
    .WithToolsFromAssembly();

// CORS: this is read-only public data and MCP clients are mostly non-browser, so stay permissive
// for known MCP hosts, but never answer `*`. Allowed hosts come from config (Cors:AllowedHosts,
// e.g. env Cors__AllowedHosts__0=...). An entry matches the host itself and any subdomain.
var allowedHosts = builder.Configuration.GetSection("Cors:AllowedHosts").Get<string[]>()
    is { Length: > 0 } configuredHosts
    ? configuredHosts
    : new[]
    {
        "claude.ai", "chatgpt.com", "openai.com",
        "nomadstays.com", "digitalnomadvisa.com", "localhost"
    };

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.SetIsOriginAllowed(origin =>
              {
                  if (!Uri.TryCreate(origin, UriKind.Absolute, out var uri)) return false;
                  if (uri.Scheme != Uri.UriSchemeHttps && !(uri.Scheme == Uri.UriSchemeHttp && uri.Host == "localhost")) return false;
                  return allowedHosts.Any(h =>
                      uri.Host.Equals(h, StringComparison.OrdinalIgnoreCase) ||
                      uri.Host.EndsWith("." + h, StringComparison.OrdinalIgnoreCase));
              })
              .AllowAnyHeader()
              .AllowAnyMethod()
              .WithExposedHeaders("Mcp-Session-Id");   // no AllowCredentials: public, read-only data
    });
});

// Per-IP rate limit (default 120 requests/minute, override with RateLimit:PerMinute). /health is exempt
// so container health checks never get throttled.
var permitPerMinute = builder.Configuration.GetValue<int?>("RateLimit:PerMinute") ?? 120;
builder.Services.AddRateLimiter(o =>
{
    o.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    o.GlobalLimiter = System.Threading.RateLimiting.PartitionedRateLimiter.Create<HttpContext, string>(ctx =>
    {
        if (ctx.Request.Path.StartsWithSegments("/health"))
            return System.Threading.RateLimiting.RateLimitPartition.GetNoLimiter("health");
        var ip = ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        return System.Threading.RateLimiting.RateLimitPartition.GetFixedWindowLimiter(ip, _ =>
            new System.Threading.RateLimiting.FixedWindowRateLimiterOptions
            {
                PermitLimit = permitPerMinute,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0
            });
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

// Behind Coolify's reverse proxy: use X-Forwarded-For so the limiter sees real client IPs
// (the container is only reachable through the proxy).
var forwarded = new ForwardedHeadersOptions
{
    ForwardedHeaders = Microsoft.AspNetCore.HttpOverrides.ForwardedHeaders.XForwardedFor
                     | Microsoft.AspNetCore.HttpOverrides.ForwardedHeaders.XForwardedProto,
    ForwardLimit = 1
};
forwarded.KnownIPNetworks.Clear();
forwarded.KnownProxies.Clear();
app.UseForwardedHeaders(forwarded);

app.UseCors();
app.UseRateLimiter();
app.UseDefaultFiles();
app.UseStaticFiles();
app.MapMcp("/mcp");
app.MapGet("/health", () => Results.Ok(new { status = "ok", service = "digitalnomadvisa-mcp" }));

app.Run();
