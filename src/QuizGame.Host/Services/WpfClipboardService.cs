using System.Windows;

namespace QuizGame.Host.Services;

/// WPF implementation of <see cref="IClipboardService"/>.
public sealed class WpfClipboardService : IClipboardService
{
    public void SetText(string text) => Clipboard.SetText(text);
}
