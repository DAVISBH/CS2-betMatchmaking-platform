using Cs2MatchPlatform.Api.Domain.Enums;

namespace Cs2MatchPlatform.Api.Domain.Entities;

public class MatchParticipant
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid MatchId { get; set; }
    public Match Match { get; set; } = null!;

    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    public TeamSide Team { get; set; }
    public bool IsCaptain { get; set; }
    public ReadyStatus ReadyStatus { get; set; } = ReadyStatus.Pending;
    public bool ConnectedToServer { get; set; }
    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
}
