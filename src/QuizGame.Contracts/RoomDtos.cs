namespace QuizGame.Contracts;

/// Result of creating a room (POST /rooms).
public sealed record CreateRoomResponse(Guid SessionId, string RoomCode, string JoinUrl);

/// Join request body (POST /rooms/{code}/join).
public sealed record JoinRequest(string Name);

/// Result of joining: the player token plus the player's own info.
public sealed record JoinResponse(string Token, PlayerSummary Player, DateTimeOffset ExpiresAt);

/// Lightweight room-existence check (GET /rooms/{code}/exists).
public sealed record RoomExistsResponse(bool Exists, GamePhase? Phase);
