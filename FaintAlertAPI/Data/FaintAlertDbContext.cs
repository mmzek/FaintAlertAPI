using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FaintAlertAPI.Data;

/// <summary>
/// EF Core context: Identity tables (users with Guid keys) plus application data.
/// All application data is owned by a user and deleted with it (cascade).
/// </summary>
public class FaintAlertDbContext(DbContextOptions<FaintAlertDbContext> options)
    : IdentityDbContext<User, IdentityRole<Guid>, Guid>(options)
{
    public DbSet<EmergencyContact> EmergencyContacts => Set<EmergencyContact>();
    public DbSet<UserSettings> UsersSettings => Set<UserSettings>();
    public DbSet<RiskAlert> RiskAlerts => Set<RiskAlert>();
    public DbSet<FallAlert> FallAlerts => Set<FallAlert>();
    public DbSet<MinuteSummary> MinuteSummaries => Set<MinuteSummary>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<User>(user =>
        {
            user.ToTable("Users");
            user.Property(u => u.DisplayName).IsRequired().HasMaxLength(User.DisplayNameMaxLength);
        });

        // one emergency contact per user (API is /api/emergency-contact, singular)
        builder.Entity<User>()
            .HasOne(user => user.EmergencyContact)
            .WithOne(contact => contact.User)
            .HasForeignKey<EmergencyContact>(contact => contact.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<EmergencyContact>(contact =>
        {
            contact.Property(c => c.Name).HasMaxLength(EmergencyContact.NameMaxLength);
            contact.Property(c => c.Phone).HasMaxLength(EmergencyContact.PhoneMaxLength);
            contact.Property(c => c.Email).HasMaxLength(EmergencyContact.EmailMaxLength);
        });

        builder.Entity<User>()
            .HasOne(user => user.Settings)
            .WithOne(settings => settings.User)
            .HasForeignKey<UserSettings>(settings => settings.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<User>()
            .HasMany(user => user.RiskAlerts)
            .WithOne(alert => alert.User)
            .HasForeignKey(alert => alert.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<User>()
            .HasMany(user => user.FallAlerts)
            .WithOne(fall => fall.User)
            .HasForeignKey(fall => fall.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<User>()
            .HasMany(user => user.MinuteSummaries)
            .WithOne(minute => minute.User)
            .HasForeignKey(minute => minute.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<MinuteSummary>(minute =>
        {
            minute.HasKey(m => new { m.UserId, m.MinuteStart });
            minute.Property(m => m.RiskLevel).HasMaxLength(MinuteSummary.RiskLevelMaxLength);
        });

        builder.Entity<FallAlert>()
            .HasMany(fall => fall.RiskAlerts)
            .WithOne(alert => alert.FallAlert)
            .HasForeignKey(alert => alert.FallAlertId)
            .OnDelete(DeleteBehavior.SetNull);

        // alert ids come from the client (idempotent create), the database never generates them
        builder.Entity<RiskAlert>().Property(alert => alert.Id).ValueGeneratedNever();
        builder.Entity<FallAlert>().Property(fall => fall.Id).ValueGeneratedNever();

        // history queries filter by user and sort by time
        builder.Entity<RiskAlert>().HasIndex(alert => new { alert.UserId, alert.OccurredAt });
        builder.Entity<FallAlert>().HasIndex(fall => new { fall.UserId, fall.OccurredAt });
    }
}
