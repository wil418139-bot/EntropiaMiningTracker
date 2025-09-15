using System;
using System.Drawing;

namespace EntropiaMiningTracker.Core.Services
{
    public interface IScreenCaptureService
    {
        Bitmap CaptureRegion(Rectangle region);
        Bitmap CaptureGameWindow();
        Rectangle? FindGameWindow();
        Rectangle? FindCoordinatesRegion(Rectangle gameWindow);
    }

    public class ScreenCaptureConfiguration
    {
        public string GameWindowTitle { get; set; } = "Entropia Universe";
        public Size MinimumGameWindowSize { get; set; } = new Size(800, 600);
        public Rectangle CoordinatesRegionOffset { get; set; } = new Rectangle(10, 10, 200, 30); // Will be adjusted based on actual game UI
    }
}