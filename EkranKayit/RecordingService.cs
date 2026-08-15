using ScreenRecorderLib;
using System;
using System.IO;
using System.Threading.Tasks;

namespace EkranKayit;

public sealed class RecorderService : IDisposable
{
    private Recorder? _recorder;
    private DrawingOverlay? _overlay;
    private GlobalMouseHook? _mouseHook;
    private bool _microphoneEnabled;
    private bool _systemAudioEnabled;
    private float _microphoneVolume = 1.0f;
    private float _systemAudioVolume = 1.0f;
    private string? _outputFolder;
    private ScreenRect? _selectedRegion;

    public bool IsMicrophoneEnabled => _microphoneEnabled;
    public bool IsSystemAudioEnabled => _systemAudioEnabled;
    public event Action<string>? Completed;
    public event Action<string>? Failed;

    public Task StartAsync(RecordingSettings settings)
    {
        Directory.CreateDirectory(settings.OutputFolder);
        var audioEnabled = settings.RecordMicrophone || settings.RecordSystemAudio;
        var options = RecorderOptions.DefaultMainMonitor;
        
        options.OutputOptions = new OutputOptions
        {
            OutputFrameSize = settings.Is4K ? new ScreenSize(3840, 2160) : new ScreenSize(1920, 1080),
            SourceRect = settings.Region ?? ScreenRect.Empty,
            Stretch = StretchMode.Uniform
        };

        options.VideoEncoderOptions = new VideoEncoderOptions
        {
            Framerate = 30,
            IsFixedFramerate = true,
            IsHardwareEncodingEnabled = true,
            Bitrate = settings.Is4K ? 28_000_000 : 10_000_000
        };

        _microphoneEnabled = settings.RecordMicrophone;
        _systemAudioEnabled = settings.RecordSystemAudio;
        _microphoneVolume = Math.Clamp(settings.MicrophoneVolume, 0f, 1f);
        _systemAudioVolume = Math.Clamp(settings.SystemAudioVolume, 0f, 1f);

        options.AudioOptions = new AudioOptions
        {
            IsAudioEnabled = audioEnabled,
            IsInputDeviceEnabled = _microphoneEnabled,
            IsOutputDeviceEnabled = _systemAudioEnabled,
            AudioInputDevice = settings.MicrophoneId,
            AudioOutputDevice = settings.SystemAudioId,
            InputVolume = _microphoneVolume,
            OutputVolume = _systemAudioVolume,
            ForceInputDeviceMono = settings.AudioChannelsIndex == 1
        };

        options.MouseOptions = new MouseOptions { IsMousePointerEnabled = true };

        _overlay = new DrawingOverlay(settings.PenColor, settings.PenThickness, TimeSpan.FromSeconds(settings.FadeSeconds));
        _overlay.Show();
        _outputFolder = settings.OutputFolder;
        _selectedRegion = settings.Region;

        _mouseHook = new GlobalMouseHook(TimeSpan.FromSeconds(settings.HoldSeconds), _overlay.BeginStroke, _overlay.AddPoint, _overlay.EndStroke);
        _mouseHook.Start();

        _recorder = Recorder.CreateRecorder(options);
        _recorder.OnRecordingComplete += (_, args) => Complete(args.FilePath);
        _recorder.OnRecordingFailed += (_, args) => CompleteError(args.Error);

        var fileName = $"EkranKayit_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.mp4";
        _recorder.Record(Path.Combine(settings.OutputFolder, fileName));
        return Task.CompletedTask;
    }

    public void ToggleSystemAudio()
    {
        if (_recorder is null) return;
        _systemAudioEnabled = !_systemAudioEnabled;
        ApplyDynamicAudio();
    }

    public void ToggleMicrophone()
    {
        if (_recorder is null) return;
        _microphoneEnabled = !_microphoneEnabled;
        ApplyDynamicAudio();
    }

    public void SetMicrophoneVolume(float volume)
    {
        _microphoneVolume = Math.Clamp(volume, 0f, 1f);
        ApplyDynamicAudio();
    }

    public void SetSystemAudioVolume(float volume)
    {
        _systemAudioVolume = Math.Clamp(volume, 0f, 1f);
        ApplyDynamicAudio();
    }

    private void ApplyDynamicAudio()
    {
        if (_recorder is null) return;
        var dynamicAudio = new DynamicAudioOptions
        {
            IsInputDeviceEnabled = _microphoneEnabled,
            IsOutputDeviceEnabled = _systemAudioEnabled,
            InputVolume = _microphoneVolume,
            OutputVolume = _systemAudioVolume
        };
        _recorder.GetDynamicOptionsBuilder().SetDynamicAudioOptions(dynamicAudio).Apply();
    }

    public void Stop() => _recorder?.Stop();
    public void Pause() => _recorder?.Pause();
    public void Resume() => _recorder?.Resume();
    public string? TakeScreenshot() => _outputFolder is null ? null : ScreenshotService.Capture(_outputFolder, _selectedRegion);

    private void Complete(string path)
    {
        Cleanup();
        Completed?.Invoke(path);
    }

    private void CompleteError(string error)
    {
        Cleanup();
        Failed?.Invoke(error);
    }

    private void Cleanup()
    {
        System.Windows.Application.Current.Dispatcher.Invoke(() => _overlay?.Close());
        _overlay = null;
        _mouseHook?.Dispose();
        _mouseHook = null;
        _recorder?.Dispose();
        _recorder = null;
    }

    public void Dispose() => Cleanup();
}
