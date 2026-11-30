namespace QuizGame.Contracts;

/// A player as shown to everyone in the room.
public sealed record PlayerSummary
{
    public Guid Id { get; init; }
    public string Name { get; init; } = "";
    public string ColorHex { get; init; } = "";
    public bool Connected { get; init; }

    /// Pick order from base selection (1-based); null until assigned.
    public int? BaseRank { get; init; }
}

/// One map cell. Layout-agnostic: the domain only needs Id and Neighbours.
public sealed record TerritoryDto
{
    public int Index { get; init; }
    public int Row { get; init; }
    public int Col { get; init; }
    public int Value { get; init; }
    public bool IsBase { get; init; }

    /// Remaining hit points. A base starts at <c>BaseHealth</c>; a normal territory is 1.
    public int Health { get; init; }

    /// Owner player id, or null if free.
    public Guid? OwnerPlayerId { get; init; }
}

/// Grid dimensions plus all cells.
public sealed record MapDto(int Rows, int Cols, IReadOnlyList<TerritoryDto> Territories);

/// One player's current score: territory value plus accumulated Duel bonus points.
public sealed record ScoreEntry(Guid PlayerId, string Name, int Score, int TerritoryCount);

/// Public view of the round in progress (no correct answer).
public sealed record CurrentRoundDto
{
    public Guid RoundId { get; init; }
    public RoundKind Kind { get; init; }
    public QuestionType QuestionType { get; init; }
    public DateTimeOffset ServerDeadlineUtc { get; init; }

    /// Attacker / defender / target for Duel rounds; null otherwise.
    public Guid? AttackerId { get; init; }
    public Guid? DefenderId { get; init; }
    public int? TargetTerritoryIndex { get; init; }
}

/// A pending territory choice. <see cref="ValidTerritoryIndices"/> is only filled for the player whose
/// turn it is and empty for everybody else. <see cref="Purpose"/> says what the choice is for.
public sealed record CurrentPickDto
{
    public Guid PickerPlayerId { get; init; }
    public DateTimeOffset PickDeadlineUtc { get; init; }
    public IReadOnlyList<int> ValidTerritoryIndices { get; init; } = [];
    public PickPurpose Purpose { get; init; }
}

/// Full room snapshot sent on (re)connect. The server's current
/// UTC lets clients compute a clock offset for the countdown.
public sealed record RoomStateDto
{
    public string RoomCode { get; init; } = "";
    public GamePhase Phase { get; init; }
    public RoomSettings Settings { get; init; } = new();
    public IReadOnlyList<PlayerSummary> Players { get; init; } = [];

    /// Current turn order (player ids), front first. Empty before the game starts.
    public IReadOnlyList<Guid> TurnOrder { get; init; } = [];

    /// 1-based number of the current Conquest or Duel round, or null outside those phases.
    public int? RoundNumber { get; init; }

    /// Total rounds configured for the current phase (Conquest or Duel), or null.
    public int? RoundsTotal { get; init; }

    public MapDto? Map { get; init; }
    public CurrentRoundDto? CurrentRound { get; init; }
    /// Whether the server currently accepts a question from the game master.
    public bool CanSendQuestion { get; init; }
    /// Territory choice in progress (base, conquest claim, expansion or duel target), otherwise null.
    public CurrentPickDto? CurrentPick { get; init; }
    /// Tiles claimed so far in the current Conquest claim stage (empty outside it).
    public IReadOnlyList<ClaimDto> PendingClaims { get; init; } = [];
    /// Pending Duel target awaiting a host question; only populated for the host.
    public DuelNominationDto? CurrentDuelNomination { get; init; }
    /// Caller-specific active question. Players must never receive HostQuestion.
    public QuestionForPlayer? PlayerQuestion { get; init; }
    public QuestionForHost? HostQuestion { get; init; }
    /// Whether the calling player has an accepted answer in the current round.
    public bool HasAnswered { get; init; }
    public AnswerCount? AnswerCount { get; init; }
    /// Latest completed round, for recovery after missing RoundClosed.
    public RoundClosedDto? LastRoundResult { get; init; }
    public IReadOnlyList<ScoreEntry> Scoreboard { get; init; } = [];
    public DateTimeOffset ServerUtcNow { get; init; }
}
