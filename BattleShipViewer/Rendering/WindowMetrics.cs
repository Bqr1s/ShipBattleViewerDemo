using System.Runtime.InteropServices;
using SFML.Graphics;
using SFML.System;

namespace BattleShipViewer.Rendering;

public static class WindowMetrics
{
    private const float ReferenceDpi = 96f;
    private const float BaseHudHeight = 72f;

    [StructLayout(LayoutKind.Sequential)]
    private struct Rect
    {
        public int Left;
        public int Top;
        public int Right;
        public int Bottom;
    }

    [DllImport("user32.dll")]
    private static extern bool GetClientRect(IntPtr hWnd, out Rect rect);

    [DllImport("user32.dll")]
    private static extern uint GetDpiForWindow(IntPtr hwnd);

    /// <summary>
    /// Drawable client area in physical pixels. On Windows this uses GetClientRect so
    /// layout matches the real framebuffer even when SFML's reported size is stale or DPI-mismatched.
    /// </summary>
    public static Vector2u GetClientSize(RenderWindow window)
    {
        if (OperatingSystem.IsWindows() && window.SystemHandle != IntPtr.Zero &&
            GetClientRect(window.SystemHandle, out Rect rect))
        {
            int width = rect.Right - rect.Left;
            int height = rect.Bottom - rect.Top;
            if (width > 0 && height > 0)
            {
                return new Vector2u((uint)width, (uint)height);
            }
        }

        return window.Size;
    }

    public static float GetDpiScale(RenderWindow window)
    {
        if (!OperatingSystem.IsWindows() || window.SystemHandle == IntPtr.Zero)
        {
            return 1f;
        }

        try
        {
            uint dpi = GetDpiForWindow(window.SystemHandle);
            if (dpi > 0)
            {
                return dpi / ReferenceDpi;
            }
        }
        catch (DllNotFoundException)
        {
        }
        catch (EntryPointNotFoundException)
        {
        }

        return 1f;
    }

    public static float HudHeight(RenderWindow window) => BaseHudHeight * GetDpiScale(window);

    public static void ApplyDefaultView(RenderWindow window, Vector2u clientSize)
    {
        window.SetView(new View(new FloatRect(0f, 0f, clientSize.X, clientSize.Y)));
    }
}
