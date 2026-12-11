using WinLens.Layout;

namespace WinLens.Core.Tests;

public class CrosshairCursorTests
{
    [Fact]
    public void File_IsACursorWithOneImagePerSize_HotspotInTheCentre()
    {
        var bytes = CrosshairCursor.Build();
        Assert.Equal(2, BitConverter.ToUInt16(bytes, 2)); // type: cursor
        Assert.Equal(CrosshairCursor.Sizes.Length, BitConverter.ToUInt16(bytes, 4));

        int end = 0;
        for (int i = 0; i < CrosshairCursor.Sizes.Length; i++)
        {
            int entry = 6 + 16 * i, size = CrosshairCursor.Sizes[i];
            Assert.Equal(size, bytes[entry]);
            Assert.Equal(size / 2, BitConverter.ToUInt16(bytes, entry + 4));
            Assert.Equal(size / 2, BitConverter.ToUInt16(bytes, entry + 6));
            int length = BitConverter.ToInt32(bytes, entry + 8);
            int offset = BitConverter.ToInt32(bytes, entry + 12);
            Assert.Equal(40, BitConverter.ToInt32(bytes, offset));       // BITMAPINFOHEADER
            Assert.Equal(size * 2, BitConverter.ToInt32(bytes, offset + 8));
            Assert.Equal(32, BitConverter.ToUInt16(bytes, offset + 14));
            Assert.Equal(40 + size * size * 4 + (size + 31) / 32 * 4 * size, length);
            end = Math.Max(end, offset + length);
        }
        Assert.Equal(bytes.Length, end);
    }

    [Theory]
    [InlineData(32)]
    [InlineData(48)]
    [InlineData(64)]
    [InlineData(96)]
    [InlineData(128)]
    public void Cross_IsWhiteOutlinedInDark_AndTransparentElsewhere(int size)
    {
        int c = CrosshairCursor.Centre(size);
        Assert.Equal(0xFFFFFFFFu, CrosshairCursor.Pixel(size, c, c));
        Assert.Equal(0xFFFFFFFFu, CrosshairCursor.Pixel(size, c, c - size / 4));

        // Walking out from the centre along an arm: white, then the dark rim, then nothing.
        uint last = 0xFFFFFFFF;
        bool sawOutline = false;
        for (int x = c; x < size; x++)
        {
            uint p = CrosshairCursor.Pixel(size, x, c);
            if (p >> 24 is > 0 and < 0xFF) sawOutline = true;
            if (last == 0) Assert.Equal(0u, p);
            last = p;
        }
        Assert.True(sawOutline);
        Assert.Equal(0u, last);

        Assert.Equal(0u, CrosshairCursor.Pixel(size, 0, 0));
        Assert.Equal(0u, CrosshairCursor.Pixel(size, c + size / 4, c + size / 4));
    }
}
