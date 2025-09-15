using System;
using System.Drawing;
using System.Runtime.InteropServices;
using EntropiaMiningTracker.Core.Services;

namespace EntropiaMiningTracker.Windows.Services
{
    public class WindowsScreenCaptureService : IScreenCaptureService, IDisposable
    {
        private readonly ScreenCaptureConfiguration _config;
        private readonly Graphics _captureGraphics;
        private readonly Bitmap _captureBitmap;

        public WindowsScreenCaptureService(ScreenCaptureConfiguration config)
        {
            _config = config;
            _captureBitmap = new Bitmap(1, 1);
            _captureGraphics = Graphics.FromImage(_captureBitmap);
        }

        public Bitmap CaptureRegion(Rectangle region)
        {
            var bitmap = new Bitmap(region.Width, region.Height);
            using (var graphics = Graphics.FromImage(bitmap))
            {
                graphics.CopyFromScreen(region.Left, region.Top, 0, 0, region.Size);
            }
            return bitmap;
        }

        public Rectangle? FindGameWindow()
        {
            var handle = NativeMethods.FindWindow(null, _config.GameWindowTitle);
            if (handle == IntPtr.Zero)
                return null;

            NativeMethods.RECT rect;
            if (!NativeMethods.GetWindowRect(handle, out rect))
                return null;

            var rectangle = new Rectangle(
                rect.Left,
                rect.Top,
                rect.Right - rect.Left,
                rect.Bottom - rect.Top
            );

            if (rectangle.Width < _config.MinimumGameWindowSize.Width ||
                rectangle.Height < _config.MinimumGameWindowSize.Height)
                return null;

            return rectangle;
        }

        public Rectangle? FindCoordinatesRegion(Rectangle gameWindow)
        {
            // Calculate coordinates region based on game window and configured offset
            return new Rectangle(
                gameWindow.Left + _config.CoordinatesRegionOffset.Left,
                gameWindow.Top + _config.CoordinatesRegionOffset.Top,
                _config.CoordinatesRegionOffset.Width,
                _config.CoordinatesRegionOffset.Height
            );
        }

        public Bitmap CaptureGameWindow()
        {
            var gameWindow = FindGameWindow();
            if (!gameWindow.HasValue)
                return new Bitmap(1, 1); // Return an empty bitmap instead of null

            return CaptureRegion(gameWindow.Value);
        }

        public void Dispose()
        {
            _captureGraphics.Dispose();
            _captureBitmap.Dispose();
        }

        private static class NativeMethods
        {
            [DllImport("user32.dll", SetLastError = true)]
            public static extern IntPtr FindWindow(string? lpClassName, string lpWindowName);

            [DllImport("user32.dll", SetLastError = true)]
            public static extern bool GetWindowRect(IntPtr hwnd, out RECT lpRect);

            [StructLayout(LayoutKind.Sequential)]
            public struct RECT
            {
                public int Left;
                public int Top;
                public int Right;
                public int Bottom;
            }
        }
    }
}