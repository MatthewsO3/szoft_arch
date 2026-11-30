namespace QuizGame.Server.Auth;

/// JWT role values.
public static class Roles
{
    public const string GameMaster = "GameMaster";
    public const string Player = "Player";
}

/// Custom JWT claim names.
public static class ClaimNames
{
    /// Room code a player token is bound to.
    public const string Room = "room";
}
