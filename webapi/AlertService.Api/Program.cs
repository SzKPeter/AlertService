using System.Text;
using System.Text.Json.Serialization;
using AlertService.Api.BackgroundServices;
using AlertService.Api.Contracts.Auth;
using AlertService.Api.Contracts.Events;
using AlertService.Api.Security;
using AlertService.Application.Abstractions.Persistence;
using AlertService.Application.Events;
using AlertService.Application.Topics;
using AlertService.Infrastructure.Identity;
using AlertService.Infrastructure.Persistence;
using AlertService.Infrastructure.Persistence.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddCors(options => options.AddDefaultPolicy(policy =>
    policy.WithOrigins("http://localhost:5173")
        .AllowAnyHeader()
        .AllowAnyMethod()));

builder.Services.AddDbContext<AlertServiceDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("AlertService")));

builder.Services
    .AddIdentityCore<ApplicationUser>(options =>
    {
        options.User.RequireUniqueEmail = true;
        options.Password.RequiredLength = 8;
        options.Password.RequireNonAlphanumeric = false;
    })
    .AddRoles<IdentityRole<Guid>>()
    .AddEntityFrameworkStores<AlertServiceDbContext>();

var jwtOptions = builder.Configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>()
    ?? throw new InvalidOperationException("JWT configuration is missing.");

builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection(JwtOptions.SectionName));
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtOptions.Issuer,
            ValidateAudience = true,
            ValidAudience = jwtOptions.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SigningKey)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(30)
        };
    });
builder.Services.AddAuthorization();

builder.Services.AddScoped<IAlertTopicRepository, AlertTopicRepository>();
builder.Services.AddScoped<IWorldEventRepository, WorldEventRepository>();
builder.Services.AddScoped<IBackgroundWorkRepository, BackgroundWorkRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IAlertTopicService, AlertTopicService>();
builder.Services.AddScoped<IEventIngestionService, EventIngestionService>();
builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();
builder.Services.AddScoped<DatabaseInitializer>();
builder.Services.AddHostedService<AlertMatchingWorker>();

var app = builder.Build();

app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

using (var scope = app.Services.CreateScope())
{
    var initializer = scope.ServiceProvider.GetRequiredService<DatabaseInitializer>();
    await initializer.InitializeAsync(CancellationToken.None);
}

app.MapGet("/api/health", () => Results.Ok(new { status = "healthy" })).AllowAnonymous();

var auth = app.MapGroup("/api/auth").AllowAnonymous();
auth.MapPost("/register", async (RegisterRequest request, UserManager<ApplicationUser> userManager) =>
{
    var user = new ApplicationUser
    {
        Id = Guid.NewGuid(),
        UserName = request.Email,
        Email = request.Email
    };
    var result = await userManager.CreateAsync(user, request.Password);
    if (!result.Succeeded)
    {
        return Results.ValidationProblem(result.Errors.ToDictionary(error => error.Code, error => new[] { error.Description }));
    }

    await userManager.AddToRoleAsync(user, "User");
    return Results.Created($"/api/users/{user.Id}", new { user.Id, user.Email });
});

auth.MapPost("/login", async (LoginRequest request, UserManager<ApplicationUser> userManager, IJwtTokenService tokenService) =>
{
    var user = await userManager.FindByEmailAsync(request.Email);
    if (user is null || !await userManager.CheckPasswordAsync(user, request.Password))
    {
        return Results.Unauthorized();
    }

    return Results.Ok(new { accessToken = await tokenService.CreateAsync(user) });
});

app.MapGet("/api/topics", async (IAlertTopicService topicService, CancellationToken cancellationToken) =>
    Results.Ok(await topicService.GetEnabledAsync(cancellationToken)))
    .RequireAuthorization();

app.MapPost("/api/events", async (IngestEventRequest request, IEventIngestionService ingestionService, CancellationToken cancellationToken) =>
    {
        if (request.Category is null || request.Severity is null || request.OccurredUtc is null)
        {
            return Results.ValidationProblem(new Dictionary<string, string[]>
            {
                ["event"] = ["Category, severity, and occurredUtc are required."]
            });
        }

        var result = await ingestionService.IngestAsync(new IngestEventCommand(
            request.Source,
            request.ExternalId,
            request.Title,
            request.Description,
            request.Category.Value,
            request.Severity.Value,
            request.OccurredUtc.Value), cancellationToken);

        return Results.Accepted($"/api/events/{result.EventId}", result);
    })
    .RequireAuthorization(policy => policy.RequireRole("Admin"));

app.Run();

