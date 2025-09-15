namespace EntropiaMiningTracker.Core.Models
{
    public class ClaimStatistics
    {
        public Dictionary<string, int> ResourceFrequency { get; init; } = new();
        public Dictionary<string, float> AverageSizeByResource { get; init; } = new();
        public Dictionary<string, float> TotalSizeByResource { get; init; } = new();
        public TimeSpan AverageTimeBetweenClaims { get; init; }
        public float TotalClaimSize { get; init; }
        public int TotalClaimCount { get; init; }
        public List<HeatmapPoint> HeatmapData { get; init; } = new();
    }

    public class HeatmapPoint
    {
        public required float X { get; init; }
        public required float Y { get; init; }
        public required float Z { get; init; }
        public required float Intensity { get; init; }
        public required string Resource { get; init; }
    }
}