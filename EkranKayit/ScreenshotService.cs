using ScreenRecorderLib;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

namespace EkranKayit;

internal static class ScreenshotService
{
    internal static string Capture(string folder, ScreenRect? selectedRegion)
    {
        var bounds = selectedRegion is null
            ? System.Windows.Forms.SystemInformation.VirtualScreen
            : Rectangle.FromLTRB((int)selectedRegion.Left, (int)selectedRegion.Top, (int)selectedRegion.Right, (int)selectedRegion.Bottom);
        Directory.CreateDirectory(folder);
        var path = Path.Combine(folder, $"EkranGoruntusu_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.png");
        using var bitmap = new Bitmap(bounds.Width, bounds.Height, PixelFormat.Format32bppArgb);
        using (var graphics = Graphics.FromImage(bitmap)) graphics.CopyFromScreen(bounds.Left, bounds.Top, 0, 0, bounds.Size, CopyPixelOperation.SourceCopy);
        bitmap.Save(path, System.Drawing.Imaging.ImageFormat.Png);
        return path;
    }
    internal static string CaptureFull(string folder) => Capture(folder, null);
}
