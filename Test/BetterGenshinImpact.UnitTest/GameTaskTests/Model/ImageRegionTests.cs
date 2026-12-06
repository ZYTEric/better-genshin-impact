using BetterGenshinImpact.GameTask.Model.Area;
using OpenCvSharp;

namespace BetterGenshinImpact.UnitTest.GameTaskTests.Model;

public class ImageRegionTests
{
    private static ImageRegion CreateRegion(int width = 64, int height = 48)
    {
        var mat = new Mat(height, width, MatType.CV_8UC3, new Scalar(30, 60, 90));
        return new ImageRegion(mat, 0, 0);
    }

    [Fact]
    public void ToBase64_DefaultFormat_ShouldReturnJpegBytes()
    {
        using var region = CreateRegion();

        var bytes = Convert.FromBase64String(region.ToBase64());

        Assert.Equal(new byte[] { 0xFF, 0xD8, 0xFF }, bytes.Take(3).ToArray());
        using var decoded = Cv2.ImDecode(bytes, ImreadModes.Color);
        Assert.Equal(64, decoded.Width);
        Assert.Equal(48, decoded.Height);
    }

    [Fact]
    public void ToBase64_PngFormat_ShouldReturnPngBytes()
    {
        using var region = CreateRegion();

        var bytes = Convert.FromBase64String(region.ToBase64("PNG"));

        Assert.Equal(new byte[] { 0x89, 0x50, 0x4E, 0x47 }, bytes.Take(4).ToArray());
    }

    [Fact]
    public void ToBase64_OnCrop_ShouldEncodeCroppedSize()
    {
        using var region = CreateRegion();
        using var crop = region.DeriveCrop(8, 8, 16, 16);

        var bytes = Convert.FromBase64String(crop.ToBase64());

        using var decoded = Cv2.ImDecode(bytes, ImreadModes.Color);
        Assert.Equal(16, decoded.Width);
        Assert.Equal(16, decoded.Height);
    }

    [Fact]
    public void ToBase64_UnsupportedFormat_ShouldThrow()
    {
        using var region = CreateRegion();

        Assert.Throws<ArgumentOutOfRangeException>(() => region.ToBase64("bmp"));
    }

    [Fact]
    public void ToBase64_AfterDispose_ShouldThrow()
    {
        var region = CreateRegion();
        region.Dispose();

        Assert.Throws<ObjectDisposedException>(() => region.ToBase64());
    }
}
