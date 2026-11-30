namespace QuizGame.Contracts;

/// Top-level game phase. Advanced only by the game master; transitions are
/// validated server-side (no skipping, no going back).
public enum GamePhase
{
    Lobby,
    BaseSelection,
    Conquest,
    Expansion,
    Duel,
    Results
}

/// Question type. Multiple choice decides Conquest claims and Duels (correct/not);
/// estimation decides Expansion picks (closest guess).
public enum QuestionType
{
    MultipleChoice,
    Estimation
}

/// What a round is for.
public enum RoundKind
{
    /// Conquest round: everyone claims a free tile, then a shared multiple-choice question; every correct claimer keeps their tile.
    Conquest,

    /// Expansion round: one estimation question; the closest guess picks a free tile. Repeats until the map is full.
    Expansion,

    /// Duel round: the active player attacks an adjacent enemy tile with a multiple-choice question (attacker vs defender).
    Duel
}
