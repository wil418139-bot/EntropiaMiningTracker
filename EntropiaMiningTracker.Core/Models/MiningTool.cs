using System;

namespace EntropiaMiningTracker.Core.Models
{
    public class MiningTool
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public decimal MinDepth { get; set; }
        public decimal MaxDepth { get; set; }
        public decimal DecayRate { get; set; }
        public decimal Value { get; set; }
        public bool IsActive { get; set; }
        public DateTime LastUsed { get; set; }
    }
}