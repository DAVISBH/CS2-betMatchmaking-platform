namespace Cs2MatchPlatform.Api.Domain.Enums;

public enum UserRole
{
    Player,
    Admin
}

public enum ServerStatus
{
    Offline,
    Livre,
    Reservado,
    EmUso,
    Limpando,
    Manutencao
}

public enum MatchStatus
{
    Lobby,
    AguardandoConfirmacao,
    ProvisionandoServidor,
    AguardandoJogadores,
    EmAndamento,
    Finalizada,
    Cancelada,
    NoShow,
    FalhaProvisionamento
}

public enum TeamSide
{
    A,
    B
}

public enum ReadyStatus
{
    Pending,
    Accepted,
    Declined
}
