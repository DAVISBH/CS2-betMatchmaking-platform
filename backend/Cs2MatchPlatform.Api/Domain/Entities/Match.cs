using Cs2MatchPlatform.Api.Domain.Enums;

namespace Cs2MatchPlatform.Api.Domain.Entities;

public class Match
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string JoinCode { get; set; } = string.Empty;
    public Guid HostUserId { get; set; }
    public User HostUser { get; set; } = null!;

    public Guid? ServerId { get; set; }
    public GameServer? Server { get; set; }

    public string? MapName { get; set; }
    public MatchStatus Status { get; set; } = MatchStatus.Lobby;
    public string TeamAName { get; set; } = "Time A";
    public string TeamBName { get; set; } = "Time B";
    public int ScoreTeamA { get; set; }
    public int ScoreTeamB { get; set; }
    public string? ConfigTokenHash { get; set; }
    public string? FailureReason { get; set; }

    public DateTime? ReadyCheckExpiresAt { get; set; }
    public DateTime? ConnectExpiresAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? StartedAt { get; set; }
    public DateTime? FinishedAt { get; set; }
    public int ConcurrencyVersion { get; set; }

    public ICollection<MatchParticipant> Participants { get; set; } = new List<MatchParticipant>();
    public ICollection<MatchEvent> Events { get; set; } = new List<MatchEvent>();
    public ICollection<RconCommandLog> RconLogs { get; set; } = new List<RconCommandLog>();
}
