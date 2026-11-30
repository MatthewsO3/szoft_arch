namespace QuizGame.Contracts;

/// GM login / register request.
public sealed record LoginRequest(string Username, string Password);

/// Issued JWT plus who it belongs to.
public sealed record AuthResponse(string Token, string Username, DateTimeOffset ExpiresAt);
