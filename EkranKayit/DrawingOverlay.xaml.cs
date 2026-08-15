using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Shapes;

namespace EkranKayit;

public partial class DrawingOverlay : Window
{
    private readonly System.Windows.Media.Brush _brush;
    private readonly double _thickness;
    private readonly TimeSpan _fadeAfter;
    private Polyline? _activeLine;
    public DrawingOverlay(string color, double thickness, TimeSpan fadeAfter)
    {
        InitializeComponent();
        _brush = (System.Windows.Media.Brush)new BrushConverter().ConvertFromString(color)!; _thickness = thickness; _fadeAfter = fadeAfter;
        Left = SystemParameters.VirtualScreenLeft; Top = SystemParameters.VirtualScreenTop; Width = SystemParameters.VirtualScreenWidth; Height = SystemParameters.VirtualScreenHeight;
    }
    protected override void OnSourceInitialized(EventArgs e)
    {
        base.OnSourceInitialized(e);
        var hwnd = new WindowInteropHelper(this).Handle;
        var style = NativeMethods.GetWindowLong(hwnd, NativeMethods.GWL_EXSTYLE);
        NativeMethods.SetWindowLong(hwnd, NativeMethods.GWL_EXSTYLE, style | NativeMethods.WS_EX_TRANSPARENT | NativeMethods.WS_EX_NOACTIVATE | NativeMethods.WS_EX_TOOLWINDOW);
    }
    public void BeginStroke(System.Drawing.Point p) => Dispatcher.BeginInvoke(() =>
    {
        _activeLine = new Polyline { Stroke = _brush, StrokeThickness = _thickness, StrokeLineJoin = PenLineJoin.Round, StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round };
        InkCanvas.Children.Add(_activeLine); AddPointCore(p);
    });
    public void AddPoint(System.Drawing.Point p) => Dispatcher.BeginInvoke(() => AddPointCore(p));
    public void EndStroke()
    {
        Dispatcher.BeginInvoke(async () =>
        {
            var line = _activeLine; _activeLine = null;
            if (line is null) return;
            await Task.Delay(_fadeAfter);
            InkCanvas.Children.Remove(line);
        });
    }
    private void AddPointCore(System.Drawing.Point p) => _activeLine?.Points.Add(new System.Windows.Point(p.X - Left, p.Y - Top));
}
