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

builder.Services.AddMcpServer()
    .WithHttpTransport()
    .WithToolsFromAssembly();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseCors();
app.UseDefaultFiles();
app.UseStaticFiles();
app.MapMcp("/mcp");
app.MapGet("/health", () => Results.Ok(new { status = "ok", service = "digitalnomadvisa-mcp" }));

app.Run();
