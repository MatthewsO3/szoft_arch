namespace QuizGame.Host.Services;

/// <summary>Generates QR code PNG images from text payloads.</summary>
public interface IQrCodeService
{
    byte[] GeneratePng(string payload, int pixelsPerModule = 10);
}
