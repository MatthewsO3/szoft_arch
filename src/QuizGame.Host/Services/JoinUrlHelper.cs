namespace QuizGame.Host.Services;

/// Helpers for inspecting player join URLs.
public static class JoinUrlHelper
{
    public static bool IsLoopbackUrl(string? url) =>
        Uri.TryCreate(url, UriKind.Absolute, out var uri) && uri.IsLoopback;
}
