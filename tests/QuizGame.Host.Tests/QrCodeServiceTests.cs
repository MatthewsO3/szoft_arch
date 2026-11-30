using System.Buffers.Binary;
using System.Text;
using QuizGame.Host.Services;

namespace QuizGame.Host.Tests;

public class QrCodeServiceTests
{
    private readonly QrCodeService _sut = new();

    [Fact]
    public void GeneratePng_WithValidJoinUrl_ReturnsSquarePngImage()
    {
        var bytes = _sut.GeneratePng("https://quiz.example.com/?code=123456");

        Assert.True(bytes.Length > 32);
        Assert.Equal(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A }, bytes[..8]);
        Assert.Equal("IHDR", Encoding.ASCII.GetString(bytes, 12, 4));

        var width = BinaryPrimitives.ReadInt32BigEndian(bytes.AsSpan(16, 4));
        var height = BinaryPrimitives.ReadInt32BigEndian(bytes.AsSpan(20, 4));
        Assert.True(width > 0);
        Assert.Equal(width, height);
    }

    [Fact]
    public void GeneratePng_DifferentRoomUrls_ProduceDifferentImages()
    {
        var first = _sut.GeneratePng("https://quiz.example.com/?code=123456");
        var second = _sut.GeneratePng("https://quiz.example.com/?code=654321");

        Assert.NotEqual(first, second);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void GeneratePng_BlankPayload_ThrowsArgumentException(string payload)
    {
        Assert.Throws<ArgumentException>(() => _sut.GeneratePng(payload));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-4)]
    public void GeneratePng_NonPositiveModuleSize_ThrowsArgumentOutOfRangeException(int pixelsPerModule)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            _sut.GeneratePng("https://quiz.example.com/?code=123456", pixelsPerModule));
    }

    [Theory]
    [InlineData("http://localhost:5084/?code=123456", true)]
    [InlineData("http://127.0.0.1:8080/?code=123456", true)]
    [InlineData("https://quiz.example.com/?code=123456", false)]
    [InlineData("http://192.168.1.10:8080/?code=123456", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void IsLoopbackUrl_IdentifiesLocalOnlyUrls(string? url, bool expected)
    {
        Assert.Equal(expected, JoinUrlHelper.IsLoopbackUrl(url));
    }
}
