using System;
using System.IO;

namespace EkranKayit;

public sealed class UserSettings
{
    public string OutputFolder { get; set; } = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyVideos), "Ekran Kayıtları");
    public int CaptureMode { get; set; }
    public int Resolution { get; set; }
    public bool MicrophoneEnabled { get; set; } = true;
    public string? MicrophoneId { get; set; }
    public int MicrophoneVolume { get; set; } = 100;
    public bool SystemAudioEnabled { get; set; } = true;
    public string? SystemAudioId { get; set; }
    public int SystemAudioVolume { get; set; } = 100;
    public int AudioQualityIndex { get; set; }
    public int AudioChannelsIndex { get; set; }
    public int HoldSecondsIndex { get; set; } = 3;
    public int FadeSecondsIndex { get; set; } = 2;
    public int ColorIndex { get; set; }
    public int ThicknessIndex { get; set; } = 1;
    public string StartHotkey { get; set; } = "Ctrl+Alt+R";
    public string StopHotkey { get; set; } = "Ctrl+Alt+S";
    public string PauseHotkey { get; set; } = "Ctrl+Alt+D";
    public string ScreenshotHotkey { get; set; } = "Ctrl+Alt+P";
    public string RegionScreenshotHotkey { get; set; } = "Ctrl+Alt+A";
}
