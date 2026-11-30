namespace QuizGame.Server.Hubs;

/// SignalR group names: rooms = groups.
public static class GroupNames
{
    public static string Room(string code) => $"room:{code}";
    public static string Gm(string code) => $"room:{code}:gm";
    public static string Players(string code) => $"room:{code}:players";
}
