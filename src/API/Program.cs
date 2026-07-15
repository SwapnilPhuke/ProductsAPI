using ProductsAPI.API.Extensions;
using ProductsAPI.API.Middleware;
using ProductsAPI.API.Services;
using ProductsAPI.Application.Extensions;
using ProductsAPI.Application.Interfaces;
using ProductsAPI.Infrastructure.Extensions;
using ProductsAPI.Infrastructure.Logging;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// ── Logging ────────────────────────────────────────────────────────────
builder.Host.UseSerilogLogging();

// ── Services ────────────────────────────────────────────────────────────
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();

builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);

builder.Services.AddControllersWithValidation();
builder.Services.AddApiVersioningConfig();
builder.Services.AddSwaggerConfig();
builder.Services.AddCorsConfig(builder.Configuration);
builder.Services.AddResponseCompression();

// ── Build ────────────────────────────────────────────────────────────────
var app = builder.Build();

// ── Security Headers ─────────────────────────────────────────────────────
app.Use(async (context, next) =>
{
    context.Response.Headers.Append("X-Content-Type-Options", "nosniff");
    context.Response.Headers.Append("X-Frame-Options", "DENY");
    context.Response.Headers.Append("X-XSS-Protection", "1; mode=block");
    context.Response.Headers.Append("Referrer-Policy", "no-referrer");
    context.Response.Headers.Append("Permissions-Policy", "camera=(), microphone=(), geolocation=()");
    await next();
});

// ── Middleware pipeline ────────────────────────────────────────────────────
app.UseMiddleware<ErrorHandlingMiddleware>();
app.UseMiddleware<RequestLoggingMiddleware>();
app.UseSerilogRequestLogging();

if (app.Environment.IsDevelopment())
    app.UseSwaggerConfig();

app.UseHttpsRedirection();
app.UseCors("AllowedOrigins");
app.UseResponseCompression();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

// ── Database initialisation ─────────────────────────────────────────────
await app.InitializeDatabaseAsync();

app.Run();

// Needed for WebApplicationFactory in integration tests
public partial class Program { }
