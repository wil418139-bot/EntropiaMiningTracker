using System;
using System.Drawing;
using System.Runtime.Versioning;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Tesseract;
using EntropiaMiningTracker.Core.Services;

[assembly: SupportedOSPlatform("windows")]
namespace EntropiaMiningTracker.OCR.Services
{
    public class TesseractOcrService : IOcrService, IDisposable
    {
        private TesseractEngine _engine;
        private OcrConfiguration _config;

        public TesseractOcrService(OcrConfiguration config)
        {
            _config = config;
            InitializeEngine();
        }

        private void InitializeEngine()
        {
            _engine = new TesseractEngine(_config.TessdataPath, _config.Language) ?? throw new InvalidOperationException("Failed to initialize Tesseract engine");
        }

        public Task<OcrResult> ProcessClaimImageAsync(Bitmap image)
        {
            try
            {
                var result = new OcrResult();
                
                using var processedImage = PreprocessImage(image);
                string tempPath = Path.Combine(Path.GetTempPath(), $"ocr_{Guid.NewGuid()}.png");
                processedImage.Save(tempPath);
                
                using var pix = Pix.LoadFromFile(tempPath);
                using var page = _engine.Process(pix);
                var text = page.GetText();
                
                File.Delete(tempPath);

                // Implement claim text parsing
                ParseClaimText(text, result);

                result.Success = true;
                return Task.FromResult(result);
            }
            catch (Exception ex)
            {
                return Task.FromResult(new OcrResult
                {
                    Success = false,
                    ErrorMessage = ex.Message
                });
            }
        }

        public Task<bool> IsClaimImageAsync(Bitmap image)
        {
            try
            {
                using var processedImage = PreprocessImage(image);
                string tempPath = Path.Combine(Path.GetTempPath(), $"ocr_{Guid.NewGuid()}.png");
                processedImage.Save(tempPath);
                
                using var pix = Pix.LoadFromFile(tempPath);
                using var page = _engine.Process(pix);
                var text = page.GetText().ToLower();
                
                File.Delete(tempPath);

                // Check for common claim text patterns
                return Task.FromResult(text.Contains("claim") || text.Contains("depth") || text.Contains("size"));
            }
            catch
            {
                return Task.FromResult(false);
            }
        }

        public void UpdateOcrConfiguration(OcrConfiguration config)
        {
            _config = config;
            _engine.Dispose();
            InitializeEngine();
        }

        private Bitmap PreprocessImage(Bitmap original)
        {
            // Create a copy to avoid modifying the original
            var bitmap = new Bitmap(original);

            if (_config.ScaleFactor != 1.0f)
            {
                var width = (int)(bitmap.Width * _config.ScaleFactor);
                var height = (int)(bitmap.Height * _config.ScaleFactor);
                var scaled = new Bitmap(width, height);
                using var g = Graphics.FromImage(scaled);
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.DrawImage(bitmap, 0, 0, width, height);
                bitmap.Dispose();
                bitmap = scaled;
            }

            // Apply brightness and contrast adjustments if needed
            if (_config.Brightness != 0 || _config.Contrast != 0)
            {
                // Implement image adjustment logic here
            }

            return bitmap;
        }

        private void ParseClaimText(string text, OcrResult result)
        {
            // Example patterns - adjust based on actual game UI
            var depthPattern = @"Depth:\s*(\d+\.?\d*)";
            var sizePattern = @"Size:\s*(\d+\.?\d*)";
            var valuePattern = @"Value:\s*(\d+\.?\d*)\s*PED";
            var coordPattern = @"(\d+\.?\d*)\s*[,]\s*(\d+\.?\d*)"; // For coordinates

            var depthMatch = Regex.Match(text, depthPattern);
            if (depthMatch.Success)
            {
                result.Depth = decimal.Parse(depthMatch.Groups[1].Value);
            }

            var sizeMatch = Regex.Match(text, sizePattern);
            if (sizeMatch.Success)
            {
                result.Size = decimal.Parse(sizeMatch.Groups[1].Value);
            }

            var valueMatch = Regex.Match(text, valuePattern);
            if (valueMatch.Success)
            {
                result.TtValue = decimal.Parse(valueMatch.Groups[1].Value);
            }

            var coordMatch = Regex.Match(text, coordPattern);
            if (coordMatch.Success)
            {
                result.XCoordinate = decimal.Parse(coordMatch.Groups[1].Value);
                result.YCoordinate = decimal.Parse(coordMatch.Groups[2].Value);
            }

            // Extract resource type and planet based on text analysis
            // This will need to be customized based on game UI
        }

        public void Dispose()
        {
            _engine?.Dispose();
        }
    }
}