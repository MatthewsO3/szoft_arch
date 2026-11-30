namespace QuizGame.Contracts;

/// Host-only round presentation. Never send this payload to players.
public sealed record QuestionForHost(Guid RoundId, QuestionDto Question, DateTimeOffset ServerDeadlineUtc);

/// Returned by SubmitAnswer only after the server has recorded the answer.
public sealed record AnswerAccepted(Guid RoundId);

/// Args for the host opening a round. The round kind comes from the phase, so only the
/// question id is needed; a Duel also carries the attacker's confirmed target (set by the server from the nomination).
public sealed record SendQuestionRequest
{
    public Guid QuestionId { get; init; }
}

/// Question pushed to players: no correct answer.
public sealed record QuestionForPlayer
{
    public Guid RoundId { get; init; }
    public QuestionType Type { get; init; }
    public DateTimeOffset ServerDeadlineUtc { get; init; }

    /// Option labels + text for multiple choice. Empty for estimation.
    public IReadOnlyList<OptionDto> Options { get; init; } = [];

    /// Unit hint for estimation questions, e.g. "km".
    public string? Unit { get; init; }
}

/// A player's answer intent. Exactly one field set by type.
public sealed record SubmitAnswerRequest
{
    public Guid RoundId { get; init; }
    public char? Option { get; init; }
    public decimal? Number { get; init; }
}

/// One line of a closed round's ranking.
public sealed record AnswerResult
{
    public Guid PlayerId { get; init; }
    public string Name { get; init; } = "";
    public int Rank { get; init; }
    public bool? IsCorrect { get; init; }

    /// Milliseconds from round start to receipt (multiple choice).
    public long? ElapsedMs { get; init; }

    /// Absolute distance from the correct number (estimation).
    public decimal? Distance { get; init; }

    /// The territory this player claimed and kept this round, if any (Conquest), or was handed (Expansion / Duel).
    public int? WonTerritoryIndex { get; init; }

    /// Bonus points this player earned this round (Duel defender / draw), if any.
    public int? BonusAwarded { get; init; }
}

/// Round result broadcast to the room.
public sealed record RoundClosedDto
{
    public Guid RoundId { get; init; }
    public RoundKind Kind { get; init; }
    public IReadOnlyList<AnswerResult> Ranking { get; init; } = [];
    public char? CorrectOption { get; init; }
    public decimal? CorrectNumber { get; init; }

    /// Players who won a territory this round.
    public IReadOnlyList<Guid> WinnerPlayerIds { get; init; } = [];
}

/// Sent to the current picker/claimer. The purpose depends on the phase.
public sealed record PickRequest(IReadOnlyList<int> ValidTerritoryIndices, DateTimeOffset PickDeadlineUtc, PickPurpose Purpose);

/// Sent to everyone except the current picker: who is choosing and by when.
public sealed record PickWaitingDto(PlayerSummary Picker, DateTimeOffset PickDeadlineUtc, PickPurpose Purpose);

/// Why a player is being asked to choose a territory.
public enum PickPurpose
{
    /// BaseSelection: the chosen tile becomes the player's base.
    Base,

    /// Conquest: the chosen tile is claimed; it is only won if the player then answers the question correctly.
    ConquestClaim,

    /// Expansion: the estimation winner takes the chosen free tile.
    Expansion,

    /// Duel: the attacker chooses an adjacent enemy tile to attack.
    DuelTarget
}

/// Spectator info for a duel the recipient is not part of.
public sealed record DuelAnnouncement(Guid AttackerId, Guid DefenderId, int TargetTerritoryIndex);

/// Host-only info that the active player has nominated a duel target, awaiting confirmation.
public sealed record DuelNominationDto(Guid AttackerId, Guid DefenderId, int TargetTerritoryIndex);

/// A tile a player has claimed in the current Conquest claim stage. It stays theirs only if they answer the question
/// correctly, but until then nobody else can claim it, so every client shows it in the claimer's colour.
public sealed record ClaimDto(Guid PlayerId, int TerritoryIndex);

/// Args for the host confirming a nominated duel: the multiple-choice question to duel with.
public sealed record ConfirmDuelRequest
{
    public Guid QuestionId { get; init; }
}

/// Host-only progress: how many of the eligible players have answered.
public sealed record AnswerCount(int Answered, int Total);

/// Map change broadcast: only the cells that changed, plus fresh scores.
public sealed record MapUpdate(IReadOnlyList<TerritoryDto> ChangedTerritories, IReadOnlyList<ScoreEntry> Scoreboard);

/// Standardized error pushed to a caller.
public sealed record ErrorDto(string Code, string Message);
