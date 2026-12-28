using Cs2MatchPlatform.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Cs2MatchPlatform.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<GameServer> GameServers => Set<GameServer>();
    public DbSet<Match> Matches => Set<Match>();
    public DbSet<MatchParticipant> MatchParticipants => Set<MatchParticipant>();
    public DbSet<MatchEvent> MatchEvents => Set<MatchEvent>();
    public DbSet<RconCommandLog> RconCommandLogs => Set<RconCommandLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(u => u.Id);
            entity.Property(u => u.SteamId64).HasMaxLength(20).IsRequired();
            entity.Property(u => u.Nickname).HasMaxLength(100).IsRequired();
            entity.Property(u => u.AvatarUrl).HasMaxLength(500);
            entity.Property(u => u.Role).HasConversion<string>().HasMaxLength(20).IsRequired();
            entity.Property(u => u.CreatedAt).IsRequired();
            entity.Property(u => u.LastLoginAt).IsRequired();

            entity.HasIndex(u => u.SteamId64).IsUnique();
        });

        modelBuilder.Entity<GameServer>(entity =>
        {
            entity.HasKey(s => s.Id);
            entity.Property(s => s.Name).HasMaxLength(100).IsRequired();
            entity.Property(s => s.Host).HasMaxLength(255).IsRequired();
            entity.Property(s => s.RconPasswordEncrypted).HasMaxLength(1024).IsRequired();
            entity.Property(s => s.Region).HasMaxLength(32).IsRequired();
            entity.Property(s => s.Status).HasConversion<string>().HasMaxLength(32).IsRequired();
            entity.Property(s => s.IsEnabled).IsRequired();
            entity.Property(s => s.ConcurrencyVersion).HasDefaultValue(0).IsConcurrencyToken();

            entity.HasIndex(s => s.Name).IsUnique();
            entity.HasIndex(s => new { s.Host, s.GamePort }).IsUnique();
            entity.HasIndex(s => s.CurrentMatchId).IsUnique();
            entity.HasIndex(s => new { s.Status, s.IsEnabled, s.LastHealthCheckAt });
        });

        modelBuilder.Entity<Match>(entity =>
        {
            entity.HasKey(m => m.Id);
            entity.Property(m => m.JoinCode).HasMaxLength(12).IsRequired();
            entity.Property(m => m.MapName).HasMaxLength(64);
            entity.Property(m => m.Status).HasConversion<string>().HasMaxLength(32).IsRequired();
            entity.Property(m => m.TeamAName).HasMaxLength(50).HasDefaultValue("Time A").IsRequired();
            entity.Property(m => m.TeamBName).HasMaxLength(50).HasDefaultValue("Time B").IsRequired();
            entity.Property(m => m.ScoreTeamA).HasDefaultValue(0);
            entity.Property(m => m.ScoreTeamB).HasDefaultValue(0);
            entity.Property(m => m.ConfigTokenHash).HasMaxLength(64);
            entity.Property(m => m.FailureReason).HasMaxLength(500);
            entity.Property(m => m.CreatedAt).IsRequired();
            entity.Property(m => m.ConcurrencyVersion).HasDefaultValue(0).IsConcurrencyToken();

            entity.HasIndex(m => m.JoinCode).IsUnique();
            entity.HasIndex(m => m.ConfigTokenHash).IsUnique();
            entity.HasIndex(m => new { m.Status, m.ReadyCheckExpiresAt });
            entity.HasIndex(m => new { m.Status, m.ConnectExpiresAt });

            entity.HasOne(m => m.HostUser)
                .WithMany(u => u.HostedMatches)
                .HasForeignKey(m => m.HostUserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(m => m.Server)
                .WithMany(s => s.Matches)
                .HasForeignKey(m => m.ServerId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<MatchParticipant>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Team).HasConversion<string>().HasMaxLength(8).IsRequired();
            entity.Property(p => p.IsCaptain).HasDefaultValue(false);
            entity.Property(p => p.ReadyStatus).HasConversion<string>().HasMaxLength(16).IsRequired();
            entity.Property(p => p.ConnectedToServer).HasDefaultValue(false);
            entity.Property(p => p.JoinedAt).IsRequired();

            entity.HasIndex(p => new { p.MatchId, p.UserId }).IsUnique();

            entity.HasOne(p => p.Match)
                .WithMany(m => m.Participants)
                .HasForeignKey(p => p.MatchId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(p => p.User)
                .WithMany(u => u.MatchParticipations)
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<MatchEvent>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.ExternalEventId).HasMaxLength(128);
            entity.Property(e => e.EventType).HasMaxLength(64).IsRequired();
            entity.Property(e => e.PayloadJson).IsRequired();
            entity.Property(e => e.ReceivedAt).IsRequired();

            entity.HasIndex(e => new { e.MatchId, e.ExternalEventId }).IsUnique();
            entity.HasIndex(e => new { e.MatchId, e.ReceivedAt });

            entity.HasOne(e => e.Match)
                .WithMany(m => m.Events)
                .HasForeignKey(e => e.MatchId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<RconCommandLog>(entity =>
        {
            entity.HasKey(l => l.Id);
            entity.Property(l => l.CommandMasked).HasMaxLength(500).IsRequired();
            entity.Property(l => l.ResponseSummary).HasMaxLength(1000);
            entity.Property(l => l.ExecutedAt).IsRequired();

            entity.HasIndex(l => new { l.ServerId, l.ExecutedAt });

            entity.HasOne(l => l.Server)
                .WithMany(s => s.RconLogs)
                .HasForeignKey(l => l.ServerId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(l => l.Match)
                .WithMany(m => m.RconLogs)
                .HasForeignKey(l => l.MatchId)
                .OnDelete(DeleteBehavior.SetNull);
        });
    }
}
