using System;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using EntropiaMiningTracker.Core.Models;
using EntropiaMiningTracker.Core.Services;
using System.Runtime.Versioning;

namespace EntropiaMiningTracker.OCR.Services
{
    [SupportedOSPlatform("windows")]
    public partial class ClaimDetectionService : IClaimDetectionService
    {
        private readonly IOcrService _ocrService;
        private readonly IScreenCaptureService _screenCaptureService;
        private readonly IPositionDetectionService _positionService;
        private readonly string _screenshotsPath;
        private bool _isDetecting;
        private CancellationTokenSource? _cancellationTokenSource;

        public event EventHandler<Claim>? ClaimDetected;

        public ClaimDetectionService(
            IOcrService ocrService,
            IScreenCaptureService screenCaptureService,
            IPositionDetectionService positionService)
        {
            _ocrService = ocrService;
            _screenCaptureService = screenCaptureService;
            _positionService = positionService;
            _screenshotsPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "EntropiaMiningTracker",
                "Screenshots"
            );

            if (!Directory.Exists(_screenshotsPath))
            {
                Directory.CreateDirectory(_screenshotsPath);
            }
        }

        public void StartDetection()
        {
            if (_isDetecting)
            {
                return;
            }

            _isDetecting = true;
            _cancellationTokenSource = new CancellationTokenSource();
            Task.Run(DetectionLoopAsync, _cancellationTokenSource.Token);
        }

        public void StopDetection()
        {
            _isDetecting = false;
            _cancellationTokenSource?.Cancel();
        }

        private async Task DetectionLoopAsync()
        {
            while (_isDetecting)
            {
                try
                {
                    var screenshot = _screenCaptureService.CaptureGameWindow();
                    if (screenshot != null)
                    {
                        string screenshotPath = SaveScreenshot(screenshot);
                        var claim = await DetectClaimAsync(screenshotPath);
                        
                        if (claim != null)
                        {
                            OnClaimDetected(claim);
                        }
                    }

                    await Task.Delay(1000);
                }
                catch (Exception)
                {
                    // Log error if needed
                }
            }
        }

        public async Task<Claim?> DetectClaimAsync(string imagePath)
        {
            using (var bitmap = new Bitmap(imagePath))
            {
                var isClaimImage = await _ocrService.IsClaimImageAsync(bitmap);
                if (!isClaimImage)
                {
                    return null;
                }

                var result = await _ocrService.ProcessClaimImageAsync(bitmap);
                if (!result.Success)
                {
                    return null;
                }

                var claim = new Claim
                {
                    ScreenshotPath = imagePath,
                    DiscoveryTime = DateTime.UtcNow,
                    ResourceType = result.ResourceType,
                    Size = result.Size ?? 0,
                    IsVerified = false,
                    Planet = result.Planet
                };

                var position = _positionService.CurrentPosition ?? new Position(0, 0, 0);
                claim.XCoordinate = (decimal)position.X;
                claim.YCoordinate = (decimal)position.Y;
                claim.Depth = (decimal)position.Z;

                return claim;
            }
        }

        private string SaveScreenshot(Bitmap screenshot)
        {
            string filename = $"claim_{DateTime.UtcNow:yyyyMMddHHmmss}.png";
            string path = Path.Combine(_screenshotsPath, filename);
            screenshot.Save(path);
            return path;
        }

        private Claim? ParseClaimText(string text)
        {
            // Example patterns to match:
            // "Iron Claim (Size: 123)"
            // "Gold Claim - Size 456"
            // "Zinc Deposit - 789 size"

            var resourceMatch = ResourcePattern().Match(text);
            var sizeMatch = SizePattern().Match(text);

            if (!resourceMatch.Success || !sizeMatch.Success)
            {
                return null;
            }

            return new Claim
            {
                ResourceType = resourceMatch.Groups["resource"].Value,
                Size = decimal.Parse(sizeMatch.Groups["size"].Value),
                IsVerified = false,
                Planet = "Calypso" // Valeur par défaut
            };
        }

        private void OnClaimDetected(Claim claim)
        {
            ClaimDetected?.Invoke(this, claim);
        }

        [GeneratedRegex(@"(?<resource>\w+)\s+Claim", RegexOptions.IgnoreCase)]
        private static partial Regex ResourcePattern();

        [GeneratedRegex(@"Size[:\s]*(?<size>\d+)", RegexOptions.IgnoreCase)]
        private static partial Regex SizePattern();
    }
}