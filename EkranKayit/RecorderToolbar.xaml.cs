using ScreenRecorderLib;
using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;

namespace EkranKayit;

public partial class RecorderToolbar : Window
{
    private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromSeconds(1) };
    private readonly Stopwatch _watch = new();
    private bool _isRecording;
    private bool _isPaused;
    private DispatcherTimer? _noticeTimer;

    public event Action? StartRequested;
    public event Action? StartRegionRequested;
    public event Action? StopRequested;
    public event Action? MicrophoneToggled;
    public event Action? SystemAudioToggled;
    public event Action? SettingsRequested;
    public event Action<bool>? PauseRequested;
    public event Action? ScreenshotRequested;

    public RecorderToolbar()
    {
        InitializeComponent();
        Left = SystemParameters.WorkArea.Right - Width - 20;
        Top = SystemParameters.WorkArea.Top + (SystemParameters.WorkArea.Height - Height) / 2;

        _timer.Tick += (_, _) =>
        {
            if (_isRecording && !_isPaused)
            {
                ElapsedText.Text = _watch.Elapsed.ToString(@"mm\:ss");
            }
        };

        SetIdleState();
    }

    protected override void OnSourceInitialized(EventArgs e)
    {
        base.OnSourceInitialized(e);
        Recorder.SetExcludeFromCapture(new WindowInteropHelper(this).Handle, true);
    }

    public void SetRecordingState(bool microphoneEnabled, bool systemAudioEnabled)
    {
        _isRecording = true;
        _isPaused = false;
        _watch.Restart();
        _timer.Start();

        StatusDot.Fill = new SolidColorBrush(System.Windows.Media.Color.FromRgb(255, 77, 95)); // Red
        CollapsedDot.Fill = new SolidColorBrush(System.Windows.Media.Color.FromRgb(255, 77, 95));
        StatusTitle.Text = "KAYIT SÜRÜYOR";
        ElapsedLabel.Text = "Geçen Süre";
        ElapsedText.Text = "00:00";

        RecordingControls.Visibility = Visibility.Visible;
        StandbyControls.Visibility = Visibility.Collapsed;
        PauseButton.Content = "❚❚  Duraklat";

        SetMicrophoneAudio(microphoneEnabled);
        SetSystemAudio(systemAudioEnabled);
    }

    public void SetIdleState(string? lastStatus = null)
    {
        _isRecording = false;
        _isPaused = false;
        _timer.Stop();
        _watch.Reset();

        StatusDot.Fill = new SolidColorBrush(System.Windows.Media.Color.FromRgb(34, 197, 94)); // Green
        CollapsedDot.Fill = new SolidColorBrush(System.Windows.Media.Color.FromRgb(34, 197, 94));
        StatusTitle.Text = "KAYDA HAZIR";
        ElapsedLabel.Text = "Durum";
        ElapsedText.Text = lastStatus ?? "Hazır";
        ElapsedText.FontSize = 20;

        RecordingControls.Visibility = Visibility.Collapsed;
        StandbyControls.Visibility = Visibility.Visible;
    }

    public void SetMicrophoneAudio(bool enabled) => MicrophoneButton.Content = enabled ? "🎙️ Mik: Açık" : "🎙️ Mik: Kapalı";

    public void SetSystemAudio(bool enabled) => SystemAudioButton.Content = enabled ? "🔊 PC: Açık" : "🔇 PC: Kapalı";

    public void SetPaused(bool paused)
    {
        _isPaused = paused;
        PauseButton.Content = _isPaused ? "▶  Devam Et" : "❚❚  Duraklat";
        if (_isPaused)
        {
            StatusTitle.Text = "DURAKLATILDI";
            StatusDot.Fill = new SolidColorBrush(System.Windows.Media.Color.FromRgb(234, 179, 8)); // Yellow
        }
        else
        {
            StatusTitle.Text = "KAYIT SÜRÜYOR";
            StatusDot.Fill = new SolidColorBrush(System.Windows.Media.Color.FromRgb(255, 77, 95)); // Red
        }
    }

    public void TogglePause()
    {
        if (!_isRecording) return;
        _isPaused = !_isPaused;
        SetPaused(_isPaused);
        PauseRequested?.Invoke(_isPaused);
    }

    private void StartRecord_Click(object sender, RoutedEventArgs e) => StartRequested?.Invoke();

    private void StartRegionRecord_Click(object sender, RoutedEventArgs e) => StartRegionRequested?.Invoke();

    private void Microphone_Click(object sender, RoutedEventArgs e) => MicrophoneToggled?.Invoke();

    private void SystemAudio_Click(object sender, RoutedEventArgs e) => SystemAudioToggled?.Invoke();

    private void Stop_Click(object sender, RoutedEventArgs e)
    {
        _timer.Stop();
        StopRequested?.Invoke();
    }

    private void Settings_Click(object sender, RoutedEventArgs e) => SettingsRequested?.Invoke();

    private void Pause_Click(object sender, RoutedEventArgs e) => TogglePause();

    public void ShowScreenshotNotice()
    {
        var activeBtn = _isRecording ? ScreenshotButton : StandbyScreenshotButton;
        activeBtn.Content = "✓ Görüntü Kaydedildi!";
        _noticeTimer?.Stop();
        _noticeTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1.8) };
        _noticeTimer.Tick += (_, _) =>
        {
            activeBtn.Content = "📷  Ekran Görüntüsü Al";
            _noticeTimer?.Stop();
        };
        _noticeTimer.Start();
    }

    private void Screenshot_Click(object sender, RoutedEventArgs e) => ScreenshotRequested?.Invoke();

    private void Collapse_Click(object sender, RoutedEventArgs e)
    {
        ControlCard.Visibility = Visibility.Collapsed;
        CollapsedTab.Visibility = Visibility.Visible;
        Width = 45;
        Height = 90;
        Left = SystemParameters.WorkArea.Right - Width;
        Top = SystemParameters.WorkArea.Top + (SystemParameters.WorkArea.Height - Height) / 2;
    }

    private void Expand_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        Width = 224;
        Height = 340;
        Left = SystemParameters.WorkArea.Right - Width - 20;
        Top = SystemParameters.WorkArea.Top + (SystemParameters.WorkArea.Height - Height) / 2;
        CollapsedTab.Visibility = Visibility.Collapsed;
        ControlCard.Visibility = Visibility.Visible;
    }

    private void Card_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (e.OriginalSource == ControlCard && e.ButtonState == System.Windows.Input.MouseButtonState.Pressed)
        {
            DragMove();
        }
    }

    protected override void OnClosed(EventArgs e)
    {
        _timer.Stop();
        _noticeTimer?.Stop();
        base.OnClosed(e);
    }
}
