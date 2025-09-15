using System.Threading.Tasks;
using System.Drawing;

namespace EntropiaMiningTracker.Core.Services
{
    public interface IOcrService
    {
        Task<OcrResult> ProcessClaimImageAsync(Bitmap image);
        Task<bool> IsClaimImageAsync(Bitmap image);
        void UpdateOcrConfiguration(OcrConfiguration config);
    }

    public class OcrConfiguration
    {
        public required string Language { get; set; }
        public required string TessdataPath { get; set; }
        public float ScaleFactor { get; set; } = 1.0f;
        public int Brightness { get; set; } = 0;
        public int Contrast { get; set; } = 0;
    }

    public class OcrResult
    {
        public bool Success { get; set; }
        public string ErrorMessage { get; set; }
        public decimal? Depth { get; set; }
        public decimal? Size { get; set; }
        public string ResourceType { get; set; }
        public decimal? TtValue { get; set; }
        public decimal? XCoordinate { get; set; }
        public decimal? YCoordinate { get; set; }
        public string Planet { get; set; }
    }
}