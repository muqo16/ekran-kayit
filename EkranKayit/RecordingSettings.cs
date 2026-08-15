using ScreenRecorderLib;

namespace EkranKayit;

public record RecordingSettings(
    string OutputFolder,
    bool Is4K,
    ScreenRect? Region,
    bool RecordMicrophone,
    string? MicrophoneId,
    float MicrophoneVolume,
    bool RecordSystemAudio,
    string? SystemAudioId,
    float SystemAudioVolume,
    int AudioQualityIndex,
    int AudioChannelsIndex,
    int HoldSeconds,
    int FadeSeconds,
    string PenColor,
    double PenThickness
);
