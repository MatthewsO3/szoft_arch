namespace QuizGame.Server.Services;

/// A game master account as the auth code needs it.
public sealed record GameMasterRecord(Guid Id, string Username, string PasswordHash);

/// Storage of game masters. EF Core in production, in-memory for local dev and tests.
public interface IGameMasterStore
{
    Task<GameMasterRecord?> FindByUsernameAsync(string username, CancellationToken ct = default);

    /// Creates the account unless the username already exists (case-insensitive). True if created.
    Task<bool> CreateIfMissingAsync(string username, string passwordHash, CancellationToken ct = default);
}

/// Username / name normalisation shared by every store so the rules cannot drift.
public static class NameKey
{
    /// Upper-invariant matches the OrdinalIgnoreCase comparison the room uses for player names.
    public static string Of(string value) => value.Trim().ToUpperInvariant();
}
