using Cs2MatchPlatform.Api.Domain.Enums;

namespace Cs2MatchPlatform.Api.Domain.Entities;

public class GameServer
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string Host { get; set; } = string.Empty;
    public int GamePort { get; set; }
    public int RconPort { get; set; }
    public string RconPasswordEncrypted { get; set; } = string.Empty;
    public string Region { get; set; } = string.Empty;
    public ServerStatus Status { get; set; } = ServerStatus.Offline;
    public Guid? CurrentMatchId { get; set; }
    public DateTime? LastHealthCheckAt { get; set; }
    public bool IsEnabled { get; set; } = true;
    public int ConcurrencyVersion { get; set; }

    public ICollection<Match> Matches { get; set; } = new List<Match>();
    public ICollection<RconCommandLog> RconLogs { get; set; } = new List<RconCommandLog>();
}
