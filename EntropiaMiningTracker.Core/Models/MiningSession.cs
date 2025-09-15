using System;
using System.Collections.Generic;

namespace EntropiaMiningTracker.Core.Models
{
    public class MiningSession
    {
        public int Id { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public decimal TotalCost { get; set; }
        public decimal TotalValue { get; set; }
        public required string Planet { get; set; }
        public int MiningToolId { get; set; }
        public List<Claim> Claims { get; set; }
        public List<DropLocation> DropLocations { get; set; }
        
        public MiningSession()
        {
            Claims = new List<Claim>();
            DropLocations = new List<DropLocation>();
        }

        public decimal GetROI()
        {
            if (TotalCost == 0)
                return 0;
            return (TotalValue - TotalCost) / TotalCost * 100;
        }
    }
}