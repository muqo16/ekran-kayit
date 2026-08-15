using ScreenRecorderLib;
using System.Windows;
using System.Windows.Input;
using System.Windows.Controls;

namespace EkranKayit;
public partial class RegionSelector : Window
{
    private readonly TaskCompletionSource<ScreenRect?> _completion = new();
    private System.Drawing.Point _start;
    public RegionSelector()
    {
        InitializeComponent();
        Left = SystemParameters.VirtualScreenLeft; Top = SystemParameters.VirtualScreenTop; Width = SystemParameters.VirtualScreenWidth; Height = SystemParameters.VirtualScreenHeight;
    }
    public static Task<ScreenRect?> SelectAsync()
    {
        var selector = new RegionSelector(); selector.Show(); selector.Activate(); return selector._completion.Task;
    }
    private void Surface_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        _start = System.Windows.Forms.Cursor.Position; Selection.Visibility = Visibility.Visible; Surface.CaptureMouse();
    }
    private void Surface_MouseMove(object sender, System.Windows.Input.MouseEventArgs e)
    {
        if (!Surface.IsMouseCaptured) return;
        var current = System.Windows.Forms.Cursor.Position;
        var left = Math.Min(_start.X, current.X); var top = Math.Min(_start.Y, current.Y);
        Canvas.SetLeft(Selection, left - Left); Canvas.SetTop(Selection, top - Top);
        Selection.Width = Math.Abs(current.X - _start.X); Selection.Height = Math.Abs(current.Y - _start.Y);
    }
    private void Surface_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        Surface.ReleaseMouseCapture(); var end = System.Windows.Forms.Cursor.Position;
        var width = Math.Abs(end.X - _start.X); var height = Math.Abs(end.Y - _start.Y);
        _completion.TrySetResult(width < 20 || height < 20 ? null : new ScreenRect(Math.Min(_start.X, end.X), Math.Min(_start.Y, end.Y), width, height));
        Close();
    }
    private void Window_KeyDown(object sender, System.Windows.Input.KeyEventArgs e) { if (e.Key == System.Windows.Input.Key.Escape) { _completion.TrySetResult(null); Close(); } }
    protected override void OnClosed(EventArgs e) { _completion.TrySetResult(null); base.OnClosed(e); }
}
