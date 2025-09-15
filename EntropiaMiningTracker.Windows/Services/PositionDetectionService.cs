using System;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using EntropiaMiningTracker.Core.Services;

namespace EntropiaMiningTracker.Windows.Services
{
    public class PositionDetectionService
    {
        private readonly IScreenCaptureService _screenCaptureService;
        private readonly IOcrService _ocrService;
        private Rectangle? _lastGameWindow;
        private Rectangle? _lastCoordinatesRegion;

        public PositionDetectionService(
            IScreenCaptureService screenCaptureService,
            IOcrService ocrService)
        {
            _screenCaptureService = screenCaptureService;
            _ocrService = ocrService;
        }

        public async Task<PointF?> DetectPositionAsync()
        {
            try
            {
                // Find game window
                _lastGameWindow = _screenCaptureService.FindGameWindow();
                if (_lastGameWindow == null)
                    return null;

                // Find coordinates region
                _lastCoordinatesRegion = _screenCaptureService.FindCoordinatesRegion(_lastGameWindow.Value);
                if (_lastCoordinatesRegion == null)
                    return null;

                // Capture the coordinates region
                using var screenshot = _screenCaptureService.CaptureRegion(_lastCoordinatesRegion.Value);
                
                // Use OCR to read coordinates
                var result = await _ocrService.ProcessClaimImageAsync(screenshot);
                if (!result.Success)
                    return null;

                // Parse coordinates from OCR result
                return ParseCoordinates(result.XCoordinate, result.YCoordinate);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error detecting position: {ex.Message}");
                return null;
            }
        }

        private PointF? ParseCoordinates(decimal? x, decimal? y)
        {
            if (!x.HasValue || !y.HasValue)
                return null;

            return new PointF((float)x.Value, (float)y.Value);
        }

        public Rectangle? GetLastGameWindow() => _lastGameWindow;
        public Rectangle? GetLastCoordinatesRegion() => _lastCoordinatesRegion;
    }
}