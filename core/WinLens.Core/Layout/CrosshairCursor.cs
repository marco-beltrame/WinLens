using System;
using System.IO;

namespace WinLens.Layout;

/// <summary>
/// Builds the crosshair shown while dragging out a region, as the bytes of a .cur file.
/// Windows' own crosshair inverts the pixels under it, so over the mid-grey that the dim
/// layer makes of a white page it all but disappears. This one is white with a dark
/// outline: one of the two always stands out, whatever is underneath.
/// </summary>
public static class CrosshairCursor
{
    /// <summary>The sizes in the file; Windows picks the one matching the cursor size and DPI.</summary>
    public static readonly int[] Sizes = { 32, 48, 64, 96, 128 };

    private const uint Core = 0xFFFFFFFF;    // opaque white
    private const uint Outline = 0xE6000000; // near-opaque black

    /// <summary>A multi-size .cur file whose hotspot is the centre of the cross.</summary>
    public static byte[] Build()
    {
        var images = new byte[Sizes.Length][];
        for (int i = 0; i < Sizes.Length; i++)
            images[i] = Bitmap(Sizes[i]);

        using var ms = new MemoryStream();
        using var w = new BinaryWriter(ms);
        w.Write((ushort)0);            // reserved
        w.Write((ushort)2);            // 2 = cursor
        w.Write((ushort)Sizes.Length);

        int offset = 6 + 16 * Sizes.Length;
        for (int i = 0; i < Sizes.Length; i++)
        {
            int size = Sizes[i];
            w.Write((byte)(size >= 256 ? 0 : size)); // width
            w.Write((byte)(size >= 256 ? 0 : size)); // height
            w.Write((byte)0);                        // palette size
            w.Write((byte)0);                        // reserved
            w.Write((ushort)Centre(size));           // hotspot x
            w.Write((ushort)Centre(size));           // hotspot y
            w.Write(images[i].Length);
            w.Write(offset);
            offset += images[i].Length;
        }
        foreach (var image in images) w.Write(image);
        w.Flush();
        return ms.ToArray();
    }

    public static int Centre(int size) => size / 2;

    /// <summary>
    /// The colour of one pixel as 0xAARRGGBB, (0, 0) top-left. Lines grow with the size
    /// so the cross keeps the same weight at every scale.
    /// </summary>
    public static uint Pixel(int size, int x, int y)
    {
        double scale = size / 32.0;
        int half = (int)(scale / 2);                          // core is 2*half+1 px wide
        int border = Math.Max(1, (int)Math.Round(scale * 0.75));
        int arm = (int)Math.Round(11 * scale);                // centre to tip, core only

        int dx = Math.Abs(x - Centre(size));
        int dy = Math.Abs(y - Centre(size));

        if ((dx <= half && dy <= arm) || (dy <= half && dx <= arm)) return Core;

        int oHalf = half + border, oArm = arm + border;
        if ((dx <= oHalf && dy <= oArm) || (dy <= oHalf && dx <= oArm)) return Outline;

        return 0;
    }

    // A 32-bit BMP without the file header, as icons and cursors store it: the height is
    // doubled to count the AND mask that follows the colour rows, and rows run bottom-up.
    private static byte[] Bitmap(int size)
    {
        int maskStride = (size + 31) / 32 * 4;
        using var ms = new MemoryStream();
        using var w = new BinaryWriter(ms);
        w.Write(40);            // BITMAPINFOHEADER size
        w.Write(size);
        w.Write(size * 2);
        w.Write((ushort)1);     // planes
        w.Write((ushort)32);    // bits per pixel
        w.Write(0);             // BI_RGB
        w.Write(size * size * 4 + maskStride * size);
        w.Write(0); w.Write(0); w.Write(0); w.Write(0);

        for (int y = size - 1; y >= 0; y--)
            for (int x = 0; x < size; x++)
                w.Write(Pixel(size, x, y)); // little-endian: B, G, R, A

        // AND mask, also bottom-up: 1 where the pixel is transparent. Windows draws with
        // the alpha channel, but anything that falls back to the mask still sees the shape.
        for (int y = size - 1; y >= 0; y--)
        {
            var row = new byte[maskStride];
            for (int x = 0; x < size; x++)
                if (Pixel(size, x, y) >> 24 == 0) row[x / 8] |= (byte)(0x80 >> (x % 8));
            w.Write(row);
        }
        w.Flush();
        return ms.ToArray();
    }
}
