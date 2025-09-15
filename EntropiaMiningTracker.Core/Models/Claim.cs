using System;

namespace EntropiaMiningTracker.Core.Models
{
    public class Claim
    {
        public int Id { get; set; }
        public decimal Depth { get; set; }
        public decimal Size { get; set; }
        public required string ResourceType { get; set; }
        public decimal TtValue { get; set; }
        public decimal XCoordinate { get; set; }
        public decimal YCoordinate { get; set; }
        public required string Planet { get; set; }
        public DateTime DiscoveryTime { get; set; }
        public string? ScreenshotPath { get; set; }
        public int MiningSessionId { get; set; }
        public bool IsVerified { get; set; }
    }
}