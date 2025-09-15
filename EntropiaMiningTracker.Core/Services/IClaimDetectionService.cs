using EntropiaMiningTracker.Core.Models;

namespace EntropiaMiningTracker.Core.Services
{
    public interface IClaimDetectionService
    {
        event EventHandler<Claim>? ClaimDetected;
        void StartDetection();
        void StopDetection();
        Task<Claim?> DetectClaimAsync(string imagePath);
    }
}