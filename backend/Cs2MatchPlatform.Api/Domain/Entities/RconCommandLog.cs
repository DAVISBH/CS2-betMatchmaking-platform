namespace Cs2MatchPlatform.Api.Domain.Entities;

public class RconCommandLog
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ServerId { get; set; }
    public GameServer Server { get; set; } = null!;

    public Guid? MatchId { get; set; }
    public Match? Match { get; set; }

    public string CommandMasked { get; set; } = string.Empty;
    public bool Success { get; set; }
    public string? ResponseSummary { get; set; }
    public int DurationMs { get; set; }
    public DateTime ExecutedAt { get; set; } = DateTime.UtcNow;
}
