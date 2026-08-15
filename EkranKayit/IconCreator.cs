using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

namespace EkranKayit;

public static class IconCreator
{
    public static void Generate(string outDir)
    {
        Directory.CreateDirectory(outDir);
        var icoPath = Path.Combine(outDir, "ekran-kayit.ico");

        int[] sizes = [256, 128, 64, 48, 32, 16];
        var bitmaps = new Bitmap[sizes.Length];

        for (int i = 0; i < sizes.Length; i++)
        {
            bitmaps[i] = RenderIcon(sizes[i]);
        }

        SaveAsIco(bitmaps, icoPath);
    }

    private static Bitmap RenderIcon(int size)
    {
        var bmp = new Bitmap(size, size, PixelFormat.Format32bppArgb);
        using var g = Graphics.FromImage(bmp);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
        g.Clear(Color.Transparent);

        float padding = size * 0.05f;
        var rect = new RectangleF(padding, padding, size - 2 * padding, size - 2 * padding);
        float radius = size * 0.22f;

        // Outer rounded rect with dark metallic / navy gradient
        using (var path = GetRoundedRect(rect, radius))
        {
            using var bgBrush = new LinearGradientBrush(
                new PointF(0, 0),
                new PointF(0, size),
                Color.FromArgb(255, 28, 35, 50),
                Color.FromArgb(255, 12, 15, 24));
            g.FillPath(bgBrush, path);

            // Subtle border
            using var borderPen = new Pen(Color.FromArgb(140, 80, 110, 160), Math.Max(1f, size * 0.025f));
            g.DrawPath(borderPen, path);
        }

        // Inner lens ring
        float center = size / 2f;
        float outerRingRadius = size * 0.32f;
        var outerRingRect = new RectangleF(center - outerRingRadius, center - outerRingRadius, outerRingRadius * 2, outerRingRadius * 2);

        using (var ringPen = new Pen(Color.FromArgb(200, 60, 140, 250), Math.Max(1.5f, size * 0.04f)))
        {
            g.DrawEllipse(ringPen, outerRingRect);
        }

        // Lens body background
        float lensBodyRadius = size * 0.27f;
        var lensBodyRect = new RectangleF(center - lensBodyRadius, center - lensBodyRadius, lensBodyRadius * 2, lensBodyRadius * 2);
        using (var lensBrush = new LinearGradientBrush(
            new PointF(center - lensBodyRadius, center - lensBodyRadius),
            new PointF(center + lensBodyRadius, center + lensBodyRadius),
            Color.FromArgb(255, 18, 22, 34),
            Color.FromArgb(255, 38, 48, 70)))
        {
            g.FillEllipse(lensBrush, lensBodyRect);
        }

        // Glowing Record Core (Red / Crimson)
        float recordDotRadius = size * 0.16f;
        var dotRect = new RectangleF(center - recordDotRadius, center - recordDotRadius, recordDotRadius * 2, recordDotRadius * 2);
        using (var redBrush = new LinearGradientBrush(
            new PointF(center - recordDotRadius, center - recordDotRadius),
            new PointF(center + recordDotRadius, center + recordDotRadius),
            Color.FromArgb(255, 255, 65, 85),
            Color.FromArgb(255, 210, 15, 45)))
        {
            g.FillEllipse(redBrush, dotRect);
        }

        // Record Dot highlight reflection
        float hlRadius = recordDotRadius * 0.5f;
        var hlRect = new RectangleF(center - recordDotRadius * 0.55f, center - recordDotRadius * 0.55f, hlRadius * 1.2f, hlRadius * 0.8f);
        using (var hlBrush = new SolidBrush(Color.FromArgb(160, 255, 255, 255)))
        {
            g.FillEllipse(hlBrush, hlRect);
        }

        return bmp;
    }

    private static GraphicsPath GetRoundedRect(RectangleF bounds, float radius)
    {
        var path = new GraphicsPath();
        float diameter = radius * 2;
        var arc = new RectangleF(bounds.Location, new SizeF(diameter, diameter));

        path.AddArc(arc, 180, 90);
        arc.X = bounds.Right - diameter;
        path.AddArc(arc, 270, 90);
        arc.Y = bounds.Bottom - diameter;
        path.AddArc(arc, 0, 90);
        arc.X = bounds.Left;
        path.AddArc(arc, 90, 90);
        path.CloseFigure();
        return path;
    }

    private static void SaveAsIco(Bitmap[] bitmaps, string outputPath)
    {
        using var fs = new FileStream(outputPath, FileMode.Create, FileAccess.Write);
        using var bw = new BinaryWriter(fs);

        bw.Write((short)0); // Reserved
        bw.Write((short)1); // Type 1 = ICO
        bw.Write((short)bitmaps.Length); // Image count

        int offset = 6 + (16 * bitmaps.Length);
        var pngStreams = new byte[bitmaps.Length][];

        for (int i = 0; i < bitmaps.Length; i++)
        {
            using var ms = new MemoryStream();
            bitmaps[i].Save(ms, ImageFormat.Png);
            pngStreams[i] = ms.ToArray();
        }

        for (int i = 0; i < bitmaps.Length; i++)
        {
            var bmp = bitmaps[i];
            bw.Write((byte)(bmp.Width >= 256 ? 0 : bmp.Width));
            bw.Write((byte)(bmp.Height >= 256 ? 0 : bmp.Height));
            bw.Write((byte)0); // Color palette
            bw.Write((byte)0); // Reserved
            bw.Write((short)1); // Color planes
            bw.Write((short)32); // Bits per pixel
            bw.Write(pngStreams[i].Length); // Image size in bytes
            bw.Write(offset); // Image offset
            offset += pngStreams[i].Length;
        }

        for (int i = 0; i < pngStreams.Length; i++)
        {
            bw.Write(pngStreams[i]);
        }
    }
}
