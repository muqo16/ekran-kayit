namespace EkranKayit;

/// <summary>Combobox'ta kullanıcıya görünen ad, kayıt altyapısına ise aygıt kimliği gönderilir.</summary>
public sealed record AudioDeviceItem(string DisplayName, string? DeviceId)
{
    public override string ToString() => DisplayName;
}
