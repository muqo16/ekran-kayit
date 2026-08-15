using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace EkranKayit;

internal sealed class HotkeyManager : IDisposable
{
    private const uint MOD_ALT = 0x0001;
    private const uint MOD_CONTROL = 0x0002;
    private const uint MOD_SHIFT = 0x0004;
    private const uint MOD_WIN = 0x0008;
    private const uint MOD_NOREPEAT = 0x4000;

    private readonly nint _handle;
    private readonly HashSet<int> _registeredIds = new();

    internal HotkeyManager(nint handle) => _handle = handle;

    internal bool Register(int id, string? shortcut, out string? errorMessage)
    {
        errorMessage = null;
        Unregister(id);

        if (string.IsNullOrWhiteSpace(shortcut))
        {
            return true; // Boş kısayol geçerli (kısayol kapalı anlamında)
        }

        var parts = shortcut.Trim().Split('+', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (parts.Length == 0)
        {
            errorMessage = "Kısayol boş olamaz.";
            return false;
        }

        uint modifiers = MOD_NOREPEAT;
        string? keyPart = null;

        foreach (var part in parts)
        {
            var p = part.ToLowerInvariant();
            if (p is "ctrl" or "control") modifiers |= MOD_CONTROL;
            else if (p is "alt") modifiers |= MOD_ALT;
            else if (p is "shift") modifiers |= MOD_SHIFT;
            else if (p is "win" or "windows") modifiers |= MOD_WIN;
            else
            {
                keyPart = part;
            }
        }

        if (string.IsNullOrWhiteSpace(keyPart))
        {
            errorMessage = "En az bir tuş belirtilmelidir (örneğin R, F9, Space vb.).";
            return false;
        }

        if (!TryParseVirtualKey(keyPart, out var vk))
        {
            errorMessage = $"Desteklenmeyen veya geçersiz tuş: {keyPart}";
            return false;
        }

        if (!RegisterHotKey(_handle, id, modifiers, vk))
        {
            var err = Marshal.GetLastWin32Error();
            errorMessage = $"Bu kısayol ({shortcut}) başka bir program tarafından kullanılıyor.";
            return false;
        }

        _registeredIds.Add(id);
        return true;
    }

    internal void Unregister(int id)
    {
        if (_registeredIds.Contains(id))
        {
            UnregisterHotKey(_handle, id);
            _registeredIds.Remove(id);
        }
    }

    internal void UnregisterAll()
    {
        foreach (var id in new List<int>(_registeredIds))
        {
            UnregisterHotKey(_handle, id);
        }
        _registeredIds.Clear();
    }

    public void Dispose() => UnregisterAll();

    private static bool TryParseVirtualKey(string keyText, out uint vk)
    {
        vk = 0;
        var upper = keyText.Trim().ToUpperInvariant();

        // Single alphanumeric character: A-Z, 0-9
        if (upper.Length == 1)
        {
            char c = upper[0];
            if ((c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9'))
            {
                vk = c;
                return true;
            }
        }

        // Function keys F1 - F24
        if (upper.StartsWith("F") && int.TryParse(upper[1..], out int fIndex) && fIndex >= 1 && fIndex <= 24)
        {
            vk = (uint)(0x70 + (fIndex - 1)); // 0x70 = VK_F1
            return true;
        }

        // Named keys
        vk = upper switch
        {
            "SPACE" or "BOŞLUK" or "BOSLUK" => 0x20, // VK_SPACE
            "PRINTSCREEN" or "PRTSC" or "SNAPSHOT" or "PRINT" => 0x2C, // VK_SNAPSHOT
            "PAUSE" or "BREAK" => 0x13, // VK_PAUSE
            "INSERT" or "INS" => 0x2D, // VK_INSERT
            "DELETE" or "DEL" => 0x2E, // VK_DELETE
            "HOME" => 0x24, // VK_HOME
            "END" => 0x23, // VK_END
            "PAGEUP" or "PGUP" or "PRIOR" => 0x21, // VK_PRIOR
            "PAGEDOWN" or "PGDN" or "NEXT" => 0x22, // VK_NEXT
            "TAB" => 0x09, // VK_TAB
            "RETURN" or "ENTER" => 0x0D, // VK_RETURN
            "ESCAPE" or "ESC" => 0x1B, // VK_ESCAPE
            "BACKSPACE" or "BACK" => 0x08, // VK_BACK
            "UP" or "YUKARI" => 0x26, // VK_UP
            "DOWN" or "AŞAĞI" or "ASAGI" => 0x28, // VK_DOWN
            "LEFT" or "SOL" => 0x25, // VK_LEFT
            "RIGHT" or "SAĞ" or "SAG" => 0x27, // VK_RIGHT
            "NUMPAD0" => 0x60,
            "NUMPAD1" => 0x61,
            "NUMPAD2" => 0x62,
            "NUMPAD3" => 0x63,
            "NUMPAD4" => 0x64,
            "NUMPAD5" => 0x65,
            "NUMPAD6" => 0x66,
            "NUMPAD7" => 0x67,
            "NUMPAD8" => 0x68,
            "NUMPAD9" => 0x69,
            "MULTIPLY" => 0x6A,
            "ADD" => 0x6B,
            "SUBTRACT" => 0x6D,
            "DIVIDE" => 0x6F,
            _ => 0
        };

        return vk != 0;
    }

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool RegisterHotKey(nint hWnd, int id, uint fsModifiers, uint vk);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool UnregisterHotKey(nint hWnd, int id);
}
