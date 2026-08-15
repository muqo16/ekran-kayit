using ScreenRecorderLib;
using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media.Imaging;
using WpfComboBox = System.Windows.Controls.ComboBox;
using WpfComboBoxItem = System.Windows.Controls.ComboBoxItem;
using WpfTextBox = System.Windows.Controls.TextBox;

namespace EkranKayit;

public partial class MainWindow : Window
{
    private const int WmHotkey = 0x0312;
    private const int HotkeyIdStart = 1;
    private const int HotkeyIdStop = 2;
    private const int HotkeyIdPause = 3;
    private const int HotkeyIdScreenshot = 4;
    private const int HotkeyIdRegionScreenshot = 5;

    private readonly RecorderService _recorder = new();
    private readonly UserSettings _settings = SettingsStore.Load();
    private ScreenRect? _selectedRegion;
    private RecorderToolbar? _toolbar;
    private HotkeyManager? _hotkeys;
    private bool _isRecording;
    private bool _isPaused;

    public MainWindow()
    {
        InitializeComponent();
        SetAppIcon();
        LoadAudioDevices();
        ApplySettingsToUi();

        _recorder.Completed += path => Dispatcher.Invoke(() => RecordingFinished($"Kayıt tamamlandı: {Path.GetFileName(path)}", path));
        _recorder.Failed += error => Dispatcher.Invoke(() => RecordingFinished($"Kayıt hatası: {error}", null));
    }

    private void SetAppIcon()
    {
        try
        {
            var assetsDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets");
            var iconPath = Path.Combine(assetsDir, "ekran-kayit.ico");
            if (!File.Exists(iconPath))
            {
                IconCreator.Generate(assetsDir);
            }
            if (File.Exists(iconPath))
            {
                Icon = new BitmapImage(new Uri(iconPath, UriKind.Absolute));
            }
        }
        catch { }
    }

    private void LoadAudioDevices()
    {
        MicrophoneBox.Items.Add(new AudioDeviceItem("Varsayılan Windows mikrofonu", null));
        foreach (var device in Recorder.GetSystemAudioDevices(AudioDeviceSource.InputDevices))
        {
            MicrophoneBox.Items.Add(new AudioDeviceItem(device.FriendlyName, device.DeviceName));
        }

        SystemAudioBox.Items.Add(new AudioDeviceItem("Varsayılan Windows ses çıkışı", null));
        foreach (var device in Recorder.GetSystemAudioDevices(AudioDeviceSource.OutputDevices))
        {
            SystemAudioBox.Items.Add(new AudioDeviceItem(device.FriendlyName, device.DeviceName));
        }
    }

    private void ApplySettingsToUi()
    {
        OutputFolderBox.Text = string.IsNullOrWhiteSpace(_settings.OutputFolder)
            ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyVideos), "Ekran Kayıtları")
            : _settings.OutputFolder;

        CaptureModeBox.SelectedIndex = Clamp(_settings.CaptureMode, CaptureModeBox.Items.Count);
        ResolutionBox.SelectedIndex = Clamp(_settings.Resolution, ResolutionBox.Items.Count);
        
        MicrophoneEnabledBox.IsChecked = _settings.MicrophoneEnabled;
        SystemAudioEnabledBox.IsChecked = _settings.SystemAudioEnabled;
        MicrophoneBox.SelectedIndex = FindDeviceIndex(MicrophoneBox, _settings.MicrophoneId);
        SystemAudioBox.SelectedIndex = FindDeviceIndex(SystemAudioBox, _settings.SystemAudioId);
        
        MicVolumeSlider.Value = Math.Clamp(_settings.MicrophoneVolume, 0, 100);
        SysVolumeSlider.Value = Math.Clamp(_settings.SystemAudioVolume, 0, 100);
        MicVolText.Text = $"%{MicVolumeSlider.Value}";
        SysVolText.Text = $"%{SysVolumeSlider.Value}";

        AudioQualityBox.SelectedIndex = Clamp(_settings.AudioQualityIndex, AudioQualityBox.Items.Count);
        AudioChannelsBox.SelectedIndex = Clamp(_settings.AudioChannelsIndex, AudioChannelsBox.Items.Count);

        HoldSecondsBox.SelectedIndex = Clamp(_settings.HoldSecondsIndex, HoldSecondsBox.Items.Count);
        FadeSecondsBox.SelectedIndex = Clamp(_settings.FadeSecondsIndex, FadeSecondsBox.Items.Count);
        ColorBox.SelectedIndex = Clamp(_settings.ColorIndex, ColorBox.Items.Count);
        ThicknessBox.SelectedIndex = Clamp(_settings.ThicknessIndex, ThicknessBox.Items.Count);

        StartHotkeyBox.Text = _settings.StartHotkey;
        StopHotkeyBox.Text = _settings.StopHotkey;
        PauseHotkeyBox.Text = _settings.PauseHotkey;
        ScreenshotHotkeyBox.Text = _settings.ScreenshotHotkey;
        RegionScreenshotHotkeyBox.Text = _settings.RegionScreenshotHotkey;

        AudioSettingChanged(this, new RoutedEventArgs());
    }

    private static int Clamp(int index, int count) => Math.Clamp(index, 0, Math.Max(0, count - 1));

    private static int FindDeviceIndex(WpfComboBox box, string? id)
    {
        for (var i = 0; i < box.Items.Count; i++)
        {
            if ((box.Items[i] as AudioDeviceItem)?.DeviceId == id) return i;
        }
        return 0;
    }

    private void AudioSettingChanged(object sender, RoutedEventArgs e)
    {
        var micOn = MicrophoneEnabledBox.IsChecked == true;
        var sysOn = SystemAudioEnabledBox.IsChecked == true;

        MicrophoneBox.IsEnabled = micOn;
        MicVolumeSlider.IsEnabled = micOn;

        SystemAudioBox.IsEnabled = sysOn;
        SysVolumeSlider.IsEnabled = sysOn;
    }

    private void MicVolumeSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (MicVolText != null)
        {
            MicVolText.Text = $"%{(int)e.NewValue}";
            _recorder.SetMicrophoneVolume((float)(e.NewValue / 100.0));
        }
    }

    private void SysVolumeSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (SysVolText != null)
        {
            SysVolText.Text = $"%{(int)e.NewValue}";
            _recorder.SetSystemAudioVolume((float)(e.NewValue / 100.0));
        }
    }

    private void ChooseFolder_Click(object sender, RoutedEventArgs e)
    {
        using var picker = new System.Windows.Forms.FolderBrowserDialog
        {
            InitialDirectory = Directory.Exists(OutputFolderBox.Text) ? OutputFolderBox.Text : Environment.GetFolderPath(Environment.SpecialFolder.MyVideos),
            Description = "Video ve ekran görüntüsü kayıt klasörünü seçin",
            UseDescriptionForTitle = true
        };

        if (picker.ShowDialog() == System.Windows.Forms.DialogResult.OK)
        {
            OutputFolderBox.Text = picker.SelectedPath;
            SaveSettings();
            StatusText.Text = $"Kayıt klasörü güncellendi: {picker.SelectedPath}";
        }
    }

    private void OpenFolder_Click(object sender, RoutedEventArgs e)
    {
        var path = OutputFolderBox.Text;
        if (!Directory.Exists(path)) Directory.CreateDirectory(path);
        Process.Start("explorer.exe", path);
    }

    private async void Start_Click(object sender, RoutedEventArgs e) => await StartRecordingAsync();

    private async Task StartRecordingAsync()
    {
        if (_isRecording) return;
        try
        {
            if (CaptureModeBox.SelectedIndex == 1)
            {
                Hide();
                _toolbar?.Hide();
                _selectedRegion = await RegionSelector.SelectAsync();
                if (_selectedRegion is null)
                {
                    StatusText.Text = "Alan seçimi iptal edildi.";
                    _toolbar?.Show();
                    if (!IsVisible && _toolbar is null) Show();
                    return;
                }
            }
            else
            {
                _selectedRegion = null;
            }

            SaveSettings();
            var color = ((WpfComboBoxItem)ColorBox.SelectedItem).Tag.ToString()!;
            var thickness = double.Parse(((WpfComboBoxItem)ThicknessBox.SelectedItem).Tag.ToString()!);
            var microphone = MicrophoneBox.SelectedItem as AudioDeviceItem;
            var systemAudio = SystemAudioBox.SelectedItem as AudioDeviceItem;

            var settings = new RecordingSettings(
                OutputFolderBox.Text,
                ResolutionBox.SelectedIndex == 1,
                _selectedRegion,
                MicrophoneEnabledBox.IsChecked == true,
                microphone?.DeviceId,
                (float)(MicVolumeSlider.Value / 100.0),
                SystemAudioEnabledBox.IsChecked == true,
                systemAudio?.DeviceId,
                (float)(SysVolumeSlider.Value / 100.0),
                AudioQualityBox.SelectedIndex,
                AudioChannelsBox.SelectedIndex,
                HoldSecondsBox.SelectedIndex + 1,
                new[] { 1, 2, 3, 5, 10 }[FadeSecondsBox.SelectedIndex],
                color,
                thickness
            );

            await _recorder.StartAsync(settings);
            _isRecording = true;
            _isPaused = false;
            
            EnsureRecorderToolbar();
            _toolbar!.SetRecordingState(_recorder.IsMicrophoneEnabled, _recorder.IsSystemAudioEnabled);
            _toolbar.Show();
            Hide();
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Kayıt başlatılamadı: {ex.Message}";
            _toolbar?.SetIdleState("Hata");
        }
    }

    private void EnsureRecorderToolbar()
    {
        if (_toolbar is null)
        {
            _toolbar = new RecorderToolbar();
            _toolbar.MicrophoneToggled += () =>
            {
                _recorder.ToggleMicrophone();
                _toolbar?.SetMicrophoneAudio(_recorder.IsMicrophoneEnabled);
            };
            _toolbar.SystemAudioToggled += () =>
            {
                _recorder.ToggleSystemAudio();
                _toolbar?.SetSystemAudio(_recorder.IsSystemAudioEnabled);
            };
            _toolbar.PauseRequested += isPaused =>
            {
                _isPaused = isPaused;
                if (isPaused) _recorder.Pause();
                else _recorder.Resume();
            };
            _toolbar.ScreenshotRequested += TakeCurrentScreenshot;
            _toolbar.StopRequested += StopRecording;
            _toolbar.StartRequested += async () =>
            {
                CaptureModeBox.SelectedIndex = 0;
                await StartRecordingAsync();
            };
            _toolbar.StartRegionRequested += async () =>
            {
                CaptureModeBox.SelectedIndex = 1;
                await StartRecordingAsync();
            };
            _toolbar.SettingsRequested += () =>
            {
                Show();
                WindowState = WindowState.Normal;
                Activate();
            };
        }
    }

    private void StopRecording()
    {
        if (!_isRecording) return;
        _isRecording = false;
        _isPaused = false;
        _toolbar?.SetIdleState("Durduruldu");
        _recorder.Stop();
    }

    private void TogglePauseRecording()
    {
        if (!_isRecording) return;
        _isPaused = !_isPaused;
        if (_isPaused) _recorder.Pause();
        else _recorder.Resume();
        _toolbar?.SetPaused(_isPaused);
    }

    private void TakeCurrentScreenshot()
    {
        try
        {
            var folder = OutputFolderBox.Text;
            var path = _isRecording
                ? _recorder.TakeScreenshot()
                : ScreenshotService.CaptureFull(folder);

            _toolbar?.ShowScreenshotNotice();
            if (path != null)
            {
                StatusText.Text = $"Ekran görüntüsü kaydedildi: {Path.GetFileName(path)}";
            }
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Ekran görüntüsü alınamadı: {ex.Message}";
        }
    }

    private void TakeFullScreenshot()
    {
        try
        {
            var folder = OutputFolderBox.Text;
            var path = ScreenshotService.CaptureFull(folder);
            StatusText.Text = $"Tam ekran görüntüsü kaydedildi: {Path.GetFileName(path)}";
            _toolbar?.ShowScreenshotNotice();
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Ekran görüntüsü alınamadı: {ex.Message}";
        }
    }

    private async Task TakeRegionScreenshotAsync()
    {
        try
        {
            var wasVisible = IsVisible;
            if (wasVisible) Hide();
            _toolbar?.Hide();
            var region = await RegionSelector.SelectAsync();
            _toolbar?.Show();
            if (wasVisible) { Show(); Activate(); }

            if (region is null)
            {
                StatusText.Text = "Ekran görüntüsü alan seçimi iptal edildi.";
                return;
            }

            var folder = OutputFolderBox.Text;
            var path = ScreenshotService.Capture(folder, region);
            StatusText.Text = $"Seçili alan görüntüsü kaydedildi: {Path.GetFileName(path)}";
            _toolbar?.ShowScreenshotNotice();
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Alan görüntüsü alınamadı: {ex.Message}";
        }
    }

    private void RecordingFinished(string message, string? path)
    {
        _isRecording = false;
        _isPaused = false;
        
        EnsureRecorderToolbar();
        _toolbar!.SetIdleState("Kaydedildi");
        _toolbar.Show();

        StatusText.Text = message;
    }

    private void Hotkey_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
    {
        if (sender is not WpfTextBox textBox) return;

        var key = e.Key == Key.System ? e.SystemKey : e.Key;
        if (key is Key.LeftCtrl or Key.RightCtrl or Key.LeftAlt or Key.RightAlt or Key.LeftShift or Key.RightShift or Key.LWin or Key.RWin)
        {
            return;
        }

        e.Handled = true;

        if (key == Key.Back || key == Key.Delete)
        {
            textBox.Text = string.Empty;
            return;
        }

        var sb = new StringBuilder();
        if ((Keyboard.Modifiers & ModifierKeys.Control) != 0) sb.Append("Ctrl+");
        if ((Keyboard.Modifiers & ModifierKeys.Alt) != 0) sb.Append("Alt+");
        if ((Keyboard.Modifiers & ModifierKeys.Shift) != 0) sb.Append("Shift+");
        if ((Keyboard.Modifiers & ModifierKeys.Windows) != 0) sb.Append("Win+");

        var keyName = key switch
        {
            >= Key.D0 and <= Key.D9 => ((int)key - (int)Key.D0).ToString(),
            >= Key.NumPad0 and <= Key.NumPad9 => "Numpad" + ((int)key - (int)Key.NumPad0),
            Key.PrintScreen or Key.Snapshot => "PrtSc",
            Key.Space => "Space",
            Key.PageUp => "PageUp",
            Key.PageDown => "PageDown",
            _ => key.ToString()
        };

        sb.Append(keyName);
        textBox.Text = sb.ToString();
    }

    private void ResetHotkeys_Click(object sender, RoutedEventArgs e)
    {
        StartHotkeyBox.Text = "Ctrl+Alt+R";
        StopHotkeyBox.Text = "Ctrl+Alt+S";
        PauseHotkeyBox.Text = "Ctrl+Alt+D";
        ScreenshotHotkeyBox.Text = "Ctrl+Alt+P";
        RegionScreenshotHotkeyBox.Text = "Ctrl+Alt+A";
        ApplyHotkeys_Click(sender, e);
    }

    private void ApplyHotkeys_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            SaveSettings();
            var (successCount, errors) = ApplyHotkeys();
            if (errors.Count == 0)
            {
                StatusText.Text = "✓ Tüm kısayol tuşları kaydedildi ve etkinleştirildi.";
            }
            else
            {
                StatusText.Text = $"Kısayol uyarısı: {string.Join(" | ", errors)}";
            }
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Kısayol kaydedilemedi: {ex.Message}";
        }
    }

    private (int successCount, List<string> errors) ApplyHotkeys()
    {
        var errors = new List<string>();
        int success = 0;
        if (_hotkeys is null) return (0, errors);

        if (_hotkeys.Register(HotkeyIdStart, StartHotkeyBox.Text, out var err1)) success++;
        else if (err1 != null) errors.Add($"[Başlat: {err1}]");

        if (_hotkeys.Register(HotkeyIdStop, StopHotkeyBox.Text, out var err2)) success++;
        else if (err2 != null) errors.Add($"[Durdur: {err2}]");

        if (_hotkeys.Register(HotkeyIdPause, PauseHotkeyBox.Text, out var err3)) success++;
        else if (err3 != null) errors.Add($"[Duraklat: {err3}]");

        if (_hotkeys.Register(HotkeyIdScreenshot, ScreenshotHotkeyBox.Text, out var err4)) success++;
        else if (err4 != null) errors.Add($"[Tam Ekran SS: {err4}]");

        if (_hotkeys.Register(HotkeyIdRegionScreenshot, RegionScreenshotHotkeyBox.Text, out var err5)) success++;
        else if (err5 != null) errors.Add($"[Alan SS: {err5}]");

        return (success, errors);
    }

    private void SaveSettings()
    {
        _settings.OutputFolder = OutputFolderBox.Text;
        _settings.CaptureMode = CaptureModeBox.SelectedIndex;
        _settings.Resolution = ResolutionBox.SelectedIndex;
        
        _settings.MicrophoneEnabled = MicrophoneEnabledBox.IsChecked == true;
        _settings.MicrophoneId = (MicrophoneBox.SelectedItem as AudioDeviceItem)?.DeviceId;
        _settings.MicrophoneVolume = (int)MicVolumeSlider.Value;
        
        _settings.SystemAudioEnabled = SystemAudioEnabledBox.IsChecked == true;
        _settings.SystemAudioId = (SystemAudioBox.SelectedItem as AudioDeviceItem)?.DeviceId;
        _settings.SystemAudioVolume = (int)SysVolumeSlider.Value;

        _settings.AudioQualityIndex = AudioQualityBox.SelectedIndex;
        _settings.AudioChannelsIndex = AudioChannelsBox.SelectedIndex;

        _settings.HoldSecondsIndex = HoldSecondsBox.SelectedIndex;
        _settings.FadeSecondsIndex = FadeSecondsBox.SelectedIndex;
        _settings.ColorIndex = ColorBox.SelectedIndex;
        _settings.ThicknessIndex = ThicknessBox.SelectedIndex;

        _settings.StartHotkey = StartHotkeyBox.Text;
        _settings.StopHotkey = StopHotkeyBox.Text;
        _settings.PauseHotkey = PauseHotkeyBox.Text;
        _settings.ScreenshotHotkey = ScreenshotHotkeyBox.Text;
        _settings.RegionScreenshotHotkey = RegionScreenshotHotkeyBox.Text;

        SettingsStore.Save(_settings);
    }

    private nint WndProc(nint hwnd, int msg, nint wParam, nint lParam, ref bool handled)
    {
        if (msg != WmHotkey) return 0;
        handled = true;
        switch (wParam.ToInt32())
        {
            case HotkeyIdStart:
                _ = StartRecordingAsync();
                break;
            case HotkeyIdStop:
                StopRecording();
                break;
            case HotkeyIdPause:
                TogglePauseRecording();
                break;
            case HotkeyIdScreenshot:
                TakeFullScreenshot();
                break;
            case HotkeyIdRegionScreenshot:
                _ = TakeRegionScreenshotAsync();
                break;
        }
        return 0;
    }

    protected override void OnClosed(EventArgs e)
    {
        SaveSettings();
        _toolbar?.Close();
        _hotkeys?.Dispose();
        _recorder.Dispose();
        base.OnClosed(e);
    }

    protected override void OnSourceInitialized(EventArgs e)
    {
        base.OnSourceInitialized(e);
        var source = (HwndSource)PresentationSource.FromVisual(this)!;
        source.AddHook(WndProc);
        Recorder.SetExcludeFromCapture(new WindowInteropHelper(this).Handle, true);

        _hotkeys = new HotkeyManager(new WindowInteropHelper(this).Handle);
        try
        {
            var (_, errors) = ApplyHotkeys();
            if (errors.Count > 0)
            {
                StatusText.Text = $"Bazı kısayollar etkinleştirilemedi: {string.Join(" | ", errors)}";
            }
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Kısayollar etkinleştirilemedi: {ex.Message}";
        }
    }
}
