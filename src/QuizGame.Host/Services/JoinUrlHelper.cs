namespace QuizGame.Host.Services;

/// <summary>Helpers for inspecting player join URLs.</summary>
public static class JoinUrlHelper
{
    public static bool IsLoopbackUrl(string? url) =>
        Uri.TryCreate(url, UriKind.Absolute, out var uri) && uri.IsLoopback;
}
