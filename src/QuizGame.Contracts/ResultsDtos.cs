namespace QuizGame.Contracts;

/// One player's final placement (ties share a rank).
public sealed record FinalStanding
{
    public int Rank { get; init; }
    public Guid PlayerId { get; init; }
    public string Name { get; init; } = "";
    public int Score { get; init; }
    public int TerritoryCount { get; init; }
}

/// Broadcast when the game ends.
public sealed record GameFinishedDto(IReadOnlyList<FinalStanding> Standings, MapDto FinalMap);

/// Persisted results for a completed session (GET /sessions/{id}/results).
public sealed record SessionResultsDto
{
    public Guid SessionId { get; init; }
    public string RoomCode { get; init; } = "";
    public DateTimeOffset? StartedAt { get; init; }
    public DateTimeOffset? EndedAt { get; init; }
    public IReadOnlyList<FinalStanding> Standings { get; init; } = [];
    public IReadOnlyList<RoundClosedDto> Rounds { get; init; } = [];
}
