using AlertService.Domain.Channels;
using AlertService.Domain.Topics;
using AlertService.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace AlertService.Infrastructure.Persistence;

public sealed class DatabaseInitializer(
    AlertServiceDbContext dbContext,
    RoleManager<IdentityRole<Guid>> roleManager,
    UserManager<ApplicationUser> userManager,
    IConfiguration configuration)
{
    public async Task InitializeAsync(CancellationToken cancellationToken)
    {
        await dbContext.Database.MigrateAsync(cancellationToken);

        foreach (var roleName in new[] { "Admin", "User" })
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                var result = await roleManager.CreateAsync(new IdentityRole<Guid>(roleName));
                if (!result.Succeeded)
                {
                    throw new InvalidOperationException($"Could not create the {roleName} role.");
                }
            }
        }

        var adminEmail = configuration["SeedAdmin:Email"] ?? "admin@alertservice.local";
        var adminPassword = configuration["SeedAdmin:Password"] ?? "ChangeThisAdminPassword123!";
        var admin = await userManager.FindByEmailAsync(adminEmail);

        if (admin is null)
        {
            admin = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(admin, adminPassword);
            if (!result.Succeeded)
            {
                throw new InvalidOperationException($"Could not create the seeded administrator: {string.Join(", ", result.Errors.Select(error => error.Description))}");
            }

            await userManager.AddToRoleAsync(admin, "Admin");
        }

        if (!await dbContext.AlertTopics.AnyAsync(cancellationToken))
        {
            dbContext.AlertTopics.AddRange(
                new AlertTopic("Breaking News", "High-priority news events.", EventCategory.News),
                new AlertTopic("Market News", "Material market movement events.", EventCategory.Market),
                new AlertTopic("Natural Disasters", "Natural disaster events.", EventCategory.Disaster));

            await dbContext.SaveChangesAsync(cancellationToken);
        }

        if (!await dbContext.NotificationChannels.AnyAsync(cancellationToken))
        {
            dbContext.NotificationChannels.AddRange(
                new NotificationChannel("Email", NotificationChannelType.Email),
                new NotificationChannel("Slack", NotificationChannelType.SlackWebhook));
            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
