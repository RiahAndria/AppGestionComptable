using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication;
using Npgsql;
using Stage.Backend.Endpoints;
using Stage.Backend.Infrastructure;
using Stage.Backend.Security;
using Stage.Backend.Services;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("GestionFinance")
    ?? Environment.GetEnvironmentVariable("APP_GESTION_FINANCE_CONNECTION_STRING")
    ?? throw new InvalidOperationException(
        "Configurez ConnectionStrings__GestionFinance ou APP_GESTION_FINANCE_CONNECTION_STRING.");

builder.Services.AddSingleton(NpgsqlDataSource.Create(connectionString));
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ApiExceptionHandler>();
builder.Services.AddOpenApi();
builder.Services.AddValidation();
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter()));
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IRoleService, RoleService>();
builder.Services.AddScoped<IAccountingExerciseService, AccountingExerciseService>();
builder.Services.AddScoped<ISessionValidator, SessionValidator>();
builder.Services.AddHostedService<AccountAnonymizationService>();
builder.Services
    .AddAuthentication(SessionAuthenticationHandler.SchemeName)
    .AddScheme<AuthenticationSchemeOptions, SessionAuthenticationHandler>(
        SessionAuthenticationHandler.SchemeName, _ => { });
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("Administrators", policy =>
        policy.RequireAuthenticatedUser().RequireRole("ADMIN"));
    options.AddPolicy("UserReaders", policy =>
        policy.RequireAuthenticatedUser().RequireRole("ADMIN", "AUDITEUR"));
    options.AddPolicy("RoleManagers", policy =>
        policy.RequireAuthenticatedUser().RequireRole("ADMIN", "DIRECTION"));
    options.AddPolicy("RoleReaders", policy =>
        policy.RequireAuthenticatedUser().RequireRole("ADMIN", "DIRECTION", "AUDITEUR"));
    options.AddPolicy("FiscalPeriodManagers", policy =>
        policy.RequireAuthenticatedUser().RequireRole("ADMIN", "CHEF_COMPTABLE"));
});
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("authentication", context =>
        RateLimitPartition.GetFixedWindowLimiter(
            context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 10,
                Window = TimeSpan.FromMinutes(10),
                QueueLimit = 0
            }));
});

var app = builder.Build();
app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapAuthEndpoints();
app.MapUserEndpoints();
app.MapRoleEndpoints();
app.MapAccountingExerciseEndpoints();

await RoleService.SeedDefaultsAsync(
    app.Services.GetRequiredService<NpgsqlDataSource>(),
    app.Lifetime.ApplicationStopping);

await BootstrapAdmin.InitializeAsync(
    app.Services,
    app.Configuration,
    app.Lifetime.ApplicationStopping);

app.Run();
