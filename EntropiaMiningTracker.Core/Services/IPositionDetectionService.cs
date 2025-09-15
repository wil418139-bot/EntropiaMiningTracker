using EntropiaMiningTracker.Core.Models;

namespace EntropiaMiningTracker.Core.Services
{
    public interface IPositionDetectionService
    {
        Position? CurrentPosition { get; }
        void StartDetection();
        void StopDetection();
    }
}