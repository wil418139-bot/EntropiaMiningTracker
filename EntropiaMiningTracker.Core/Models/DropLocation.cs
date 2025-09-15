using System;

namespace EntropiaMiningTracker.Core.Models
{
    public class DropLocation
    {
        public int Id { get; set; }
        public decimal XCoordinate { get; set; }
        public decimal YCoordinate { get; set; }
        public required string Planet { get; set; }
        public DateTime Timestamp { get; set; }
        public decimal? Depth { get; set; }
        public int MiningSessionId { get; set; }
        public bool IsActive { get; set; }
    }
}