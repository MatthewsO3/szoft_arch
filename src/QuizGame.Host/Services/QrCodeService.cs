using QRCoder;

namespace QuizGame.Host.Services;

/// <summary>Generates QR code PNG bytes via QRCoder without platform-specific imaging dependencies.</summary>
public sealed class QrCodeService : IQrCodeService
{
    public byte[] GeneratePng(string payload, int pixelsPerModule = 10)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(payload);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(pixelsPerModule, 0);

        using var generator = new QRCodeGenerator();
        using var data = generator.CreateQrCode(payload, QRCodeGenerator.ECCLevel.M);
        using var png = new PngByteQRCode(data);
        return png.GetGraphic(pixelsPerModule, drawQuietZones: true);
    }
}
