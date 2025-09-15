using System.Runtime.Versioning;

namespace EntropiaMiningTracker.Core.Models
{
    [SupportedOSPlatform("windows")]
    public class ClaimInfo
    {
        public required string Resource { get; set; }
        public required float Size { get; set; }
        public required Position Location { get; set; }
        public DateTime DetectedAt { get; set; }
        public required string ImagePath { get; set; }
        public bool IsVerified { get; set; }
    }
}