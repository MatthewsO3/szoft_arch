namespace QuizGame.Host.Services;

/// Copies plain text to the system clipboard.
public interface IClipboardService
{
    void SetText(string text);
}
