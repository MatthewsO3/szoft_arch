namespace QuizGame.Contracts;

/// Tunable room rules, set by the host in the Lobby. Every rule the
/// game leaves open lives here so the game can be reconfigured without code changes.
public sealed record RoomSettings
{
    /// Map preset. Overridable; drives grid size.
    public MapPreset MapPreset { get; init; } = MapPreset.Medium;

    /// Point value of a normal territory.
    public int TerritoryValue { get; init; } = 100;

    /// Point value of a base territory.
    public int BaseValue { get; init; } = 300;

    /// Hit points of a base: it must be won in a Duel this many times before it is captured.
    public int BaseHealth { get; init; } = 3;

    /// Maximum Conquest rounds; a full map ends the phase earlier.
    public int ConquestRounds { get; init; } = 10;

    /// Maximum number of Duel rounds before the phase ends; the phase may also end when one player holds every base.
    public int DuelRounds { get; init; } = 10;

    /// Bonus points a defender earns for a correct answer in a Duel.
    public int DefenderBonus { get; init; } = 100;

    /// Bonus points each duellist earns when attacker and defender both answer correctly.
    public int DrawBonus { get; init; } = 50;

    /// Minimum connected players before the host may start.
    public int MinPlayers { get; init; } = 2;

    /// Seconds a player has to pick a territory before auto-assignment.
    public int PickTimeoutSeconds { get; init; } = 20;

    /// Default per-question answer window when the question does not override it.
    public int DefaultQuestionSeconds { get; init; } = 20;

    /// Forbid choosing a base adjacent to another base during BaseSelection (enabled by default).
    public bool DisallowAdjacentBases { get; init; } = true;
}

/// Fixed map size presets. Host may override dimensions.
public enum MapPreset
{
    Small,   // 5×5
    Medium,  // 6×8
    Large    // 8×10
}
