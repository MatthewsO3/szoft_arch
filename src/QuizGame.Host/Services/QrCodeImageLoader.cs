using System.IO;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace QuizGame.Host.Services;

/// <summary>Decodes PNG bytes into a frozen WPF ImageSource safe for cross-window binding.</summary>
internal static class QrCodeImageLoader
{
    public static ImageSource FromPng(byte[] pngBytes)
    {
        ArgumentNullException.ThrowIfNull(pngBytes);

        using var stream = new MemoryStream(pngBytes, writable: false);
        var bitmap = new BitmapImage();
        bitmap.BeginInit();
        bitmap.CacheOption = BitmapCacheOption.OnLoad;
        bitmap.StreamSource = stream;
        bitmap.EndInit();
        bitmap.Freeze();
        return bitmap;
    }
}
