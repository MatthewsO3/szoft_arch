using QuizGame.Contracts;
using QuizGame.Server.Domain;

namespace QuizGame.Server.Services;

/// Writes room history to the database. Live state stays in memory;
/// this only records that sessions and players existed. Implementations must never throw: a history write
/// failing must not break a running game.
public interface ISessionRecorder
{
    Task SessionStartedAsync(GameRoom room, CancellationToken ct = default);
    Task PlayerJoinedAsync(Guid sessionId, PlayerSummary player, CancellationToken ct = default);
    Task PlayerLeftAsync(Guid sessionId, Guid playerId, CancellationToken ct = default);
    Task SessionEndedAsync(Guid sessionId, CancellationToken ct = default);

    /// On round close insert the Round and its Answers in one transaction.
    Task RoundClosedAsync(Guid sessionId, RoundRecord round, CancellationToken ct = default);

    /// Upsert the map cells that were created or changed (by <c>Index</c> within the session).
    Task TerritoriesChangedAsync(Guid sessionId, IReadOnlyList<TerritoryRecord> territories, CancellationToken ct = default);
}

/// Runs once at startup before requests are served: migrations, admin seed, stale-session cleanup.
public interface IPersistenceInitializer
{
    Task InitializeAsync(CancellationToken ct = default);
}
