namespace QuizGame.Host.Services;

/// Generates QR code PNG images from text payloads.
public interface IQrCodeService
{
    byte[] GeneratePng(string payload, int pixelsPerModule = 10);
}
