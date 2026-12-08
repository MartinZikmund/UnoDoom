using ManagedDoom;
using Windows.System;

namespace UnoDoom.Game;

/// <summary>
/// Maps the gamepad keys a CoreWindow raises (e.g. on Xbox) to DOOM keys. A and B mean
/// select/back while a menu is open, fire/use while playing.
/// </summary>
internal static class GamepadKeys
{
    public static bool IsGamepadKey(VirtualKey key) => key is >= VirtualKey.GamepadA and <= VirtualKey.GamepadRightThumbstickLeft;

    public static DoomKey ToDoom(VirtualKey key, bool inMenu) => key switch
    {
        VirtualKey.GamepadDPadUp or VirtualKey.GamepadLeftThumbstickUp => DoomKey.Up,
        VirtualKey.GamepadDPadDown or VirtualKey.GamepadLeftThumbstickDown => DoomKey.Down,
        VirtualKey.GamepadDPadLeft or VirtualKey.GamepadLeftThumbstickLeft or VirtualKey.GamepadRightThumbstickLeft => DoomKey.Left,
        VirtualKey.GamepadDPadRight or VirtualKey.GamepadLeftThumbstickRight or VirtualKey.GamepadRightThumbstickRight => DoomKey.Right,
        VirtualKey.GamepadA => inMenu ? DoomKey.Enter : DoomKey.LControl,
        VirtualKey.GamepadB => inMenu ? DoomKey.Backspace : DoomKey.Space,
        VirtualKey.GamepadX => DoomKey.Space,
        VirtualKey.GamepadY => DoomKey.Y,
        VirtualKey.GamepadRightTrigger => DoomKey.LControl,
        VirtualKey.GamepadLeftTrigger => DoomKey.LShift,
        VirtualKey.GamepadLeftShoulder => DoomKey.A,
        VirtualKey.GamepadRightShoulder => DoomKey.D,
        VirtualKey.GamepadMenu => DoomKey.Escape,
        VirtualKey.GamepadView => DoomKey.Tab,
        _ => DoomKey.Unknown,
    };
}
