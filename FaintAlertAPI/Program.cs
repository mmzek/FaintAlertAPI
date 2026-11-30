using FaintAlertAPI.Data;
using FaintAlertAPI.Services;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<RouteOptions>(options =>
{
    options.LowercaseUrls = true;
    options.LowercaseQueryStrings = true;
});

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException("ConnectionStrings:DefaultConnection is not configured.");
}

// health data in transit to the DB must be encrypted outside local development (see docs/adr/0001)
var sslMode = new NpgsqlConnectionStringBuilder(connectionString).SslMode;
if (!builder.Environment.IsDevelopment() && sslMode is not (SslMode.Require or SslMode.VerifyCA or SslMode.VerifyFull))
{
    throw new InvalidOperationException(
        "Database connection must use SSL outside Development. Set 'SSL Mode=VerifyFull' in the connection string.");
}

builder.Services.AddDbContext<FaintAlertDbContext>(options =>
    options.UseNpgsql(connectionString));
builder.Services.AddIdentityApiEndpoints<User>()
    .AddEntityFrameworkStores<FaintAlertDbContext>();
builder.Services.AddAuthorization();

// tokens cannot be revoked, so keep access tokens short-lived (also limits the window after account deletion)
builder.Services.Configure<BearerTokenOptions>(IdentityConstants.BearerScheme, options =>
{
    options.BearerTokenExpiration = TimeSpan.FromMinutes(30);
    options.RefreshTokenExpiration = TimeSpan.FromDays(14);
});

builder.Services.AddScoped<EmergencyContactService>();
builder.Services.AddScoped<RiskAlertsService>();
builder.Services.AddScoped<FallAlertsService>();
builder.Services.AddScoped<SyncService>();

// deletes alerts older than one year (docs/adr/0001)
builder.Services.AddHostedService<DataRetentionService>();

builder.Services.AddProblemDetails();
// enums as names ("Elevated", "Confirmed") in requests and responses; numbers are still accepted on input
builder.Services.AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

// Identity endpoints: login, refresh, etc. Its /register is disabled because it cannot set DisplayName;
// registration goes through POST /api/account/register instead.
var auth = app.MapGroup("api/auth");
auth.AddEndpointFilter(async (context, next) =>
    context.HttpContext.Request.Path.Equals("/api/auth/register", StringComparison.OrdinalIgnoreCase)
        ? Results.NotFound()
        : await next(context));
auth.MapIdentityApi<User>();

app.MapControllers();

app.Run();
