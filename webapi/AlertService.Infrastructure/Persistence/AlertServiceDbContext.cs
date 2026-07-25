using AlertService.Domain.Events;
using AlertService.Domain.Processing;
using AlertService.Domain.Topics;
using AlertService.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AlertService.Infrastructure.Persistence;

public sealed class AlertServiceDbContext(DbContextOptions<AlertServiceDbContext> options)
    : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>(options)
{
    public DbSet<AlertTopic> AlertTopics => Set<AlertTopic>();
    public DbSet<WorldEvent> WorldEvents => Set<WorldEvent>();
    public DbSet<BackgroundWorkItem> BackgroundWorkItems => Set<BackgroundWorkItem>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<AlertTopic>(entity =>
        {
            entity.ToTable("AlertTopics");
            entity.HasKey(topic => topic.Id);
            entity.Property(topic => topic.Name).HasMaxLength(120).IsRequired();
            entity.Property(topic => topic.Description).HasMaxLength(500).IsRequired();
            entity.Property(topic => topic.Category).HasConversion<string>().HasMaxLength(32);
        });

        builder.Entity<WorldEvent>(entity =>
        {
            entity.ToTable("WorldEvents");
            entity.HasKey(worldEvent => worldEvent.Id);
            entity.HasIndex(worldEvent => new { worldEvent.Source, worldEvent.ExternalId }).IsUnique();
            entity.Property(worldEvent => worldEvent.Source).HasMaxLength(120).IsRequired();
            entity.Property(worldEvent => worldEvent.ExternalId).HasMaxLength(200).IsRequired();
            entity.Property(worldEvent => worldEvent.Title).HasMaxLength(300).IsRequired();
            entity.Property(worldEvent => worldEvent.Description).HasMaxLength(4000);
            entity.Property(worldEvent => worldEvent.Category).HasConversion<string>().HasMaxLength(32);
            entity.Property(worldEvent => worldEvent.Severity).HasConversion<string>().HasMaxLength(32);
        });

        builder.Entity<BackgroundWorkItem>(entity =>
        {
            entity.ToTable("BackgroundWorkItems");
            entity.HasKey(workItem => workItem.Id);
            entity.HasIndex(workItem => workItem.Status);
            entity.Property(workItem => workItem.Status).HasConversion<string>().HasMaxLength(32);
        });
    }
}
