using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EntropiaMiningTracker.Core.Models;
using EntropiaMiningTracker.Core.Repositories;

namespace EntropiaMiningTracker.Core.Services
{
    public interface IStatisticsService
    {
        Task<ClaimStatistics> GetClaimStatisticsAsync(DateTime? startDate = null, DateTime? endDate = null);
        Task<ClaimStatistics> GetMiningSessionStatisticsAsync(int miningSessionId);
        Task<Dictionary<string, float>> GetResourceEfficiencyAsync(DateTime? startDate = null, DateTime? endDate = null);
        Task<HeatmapPoint[]> GetHeatmapDataAsync(DateTime? startDate = null, DateTime? endDate = null);
    }

    public class StatisticsService : IStatisticsService
    {
        private readonly IClaimRepository _claimRepository;
        private readonly IMiningSessionRepository _miningSessionRepository;

        public StatisticsService(IClaimRepository claimRepository, IMiningSessionRepository miningSessionRepository)
        {
            _claimRepository = claimRepository;
            _miningSessionRepository = miningSessionRepository;
        }

        public async Task<ClaimStatistics> GetClaimStatisticsAsync(DateTime? startDate = null, DateTime? endDate = null)
        {
            var claims = await _claimRepository.GetAllAsync();
            
            if (startDate.HasValue)
                claims = claims.Where(c => c.DiscoveryTime >= startDate.Value).ToList();
            
            if (endDate.HasValue)
                claims = claims.Where(c => c.DiscoveryTime <= endDate.Value).ToList();

            return CalculateStatistics(claims);
        }

        public async Task<ClaimStatistics> GetMiningSessionStatisticsAsync(int miningSessionId)
        {
            var claims = await _claimRepository.GetBySessionIdAsync(miningSessionId);
            return CalculateStatistics(claims);
        }

        public async Task<Dictionary<string, float>> GetResourceEfficiencyAsync(DateTime? startDate = null, DateTime? endDate = null)
        {
            var stats = await GetClaimStatisticsAsync(startDate, endDate);
            var efficiency = new Dictionary<string, float>();

            foreach (var resource in stats.ResourceFrequency.Keys)
            {
                var frequency = stats.ResourceFrequency[resource];
                var totalSize = stats.TotalSizeByResource[resource];
                
                // Efficiency = Total size / Number of claims (average size)
                efficiency[resource] = totalSize / frequency;
            }

            return efficiency;
        }

        public async Task<HeatmapPoint[]> GetHeatmapDataAsync(DateTime? startDate = null, DateTime? endDate = null)
        {
            var claims = await _claimRepository.GetAllAsync();
            
            if (startDate.HasValue)
                claims = claims.Where(c => c.DiscoveryTime >= startDate.Value).ToList();
            
            if (endDate.HasValue)
                claims = claims.Where(c => c.DiscoveryTime <= endDate.Value).ToList();

            return GenerateHeatmapData(claims);
        }

        private static ClaimStatistics CalculateStatistics(IReadOnlyList<Claim> claims)
        {
            var resourceFrequency = new Dictionary<string, int>();
            var totalSizeByResource = new Dictionary<string, float>();
            var averageSizeByResource = new Dictionary<string, float>();
            var totalSize = 0m;
            var detectionTimes = claims.OrderBy(c => c.DiscoveryTime).Select(c => c.DiscoveryTime).ToList();

            // Calculate resource frequencies and sizes
            foreach (var claim in claims)
            {
                if (!resourceFrequency.ContainsKey(claim.ResourceType))
                {
                    resourceFrequency[claim.ResourceType] = 0;
                    totalSizeByResource[claim.ResourceType] = 0;
                }

                resourceFrequency[claim.ResourceType]++;
                totalSizeByResource[claim.ResourceType] += (float)claim.Size;
                totalSize += claim.Size;
            }

            // Calculate average sizes
            foreach (var resource in resourceFrequency.Keys)
            {
                averageSizeByResource[resource] = totalSizeByResource[resource] / resourceFrequency[resource];
            }

            // Calculate average time between claims
            var averageTimeBetweenClaims = TimeSpan.Zero;
            if (detectionTimes.Count > 1)
            {
                var totalTime = TimeSpan.Zero;
                for (int i = 1; i < detectionTimes.Count; i++)
                {
                    totalTime += detectionTimes[i] - detectionTimes[i - 1];
                }
                averageTimeBetweenClaims = TimeSpan.FromTicks(totalTime.Ticks / (detectionTimes.Count - 1));
            }

            return new ClaimStatistics
            {
                ResourceFrequency = resourceFrequency,
                AverageSizeByResource = averageSizeByResource,
                TotalSizeByResource = totalSizeByResource,
                AverageTimeBetweenClaims = averageTimeBetweenClaims,
                TotalClaimSize = (float)totalSize,
                TotalClaimCount = claims.Count,
                HeatmapData = GenerateHeatmapData(claims).ToList()
            };
        }

        private static HeatmapPoint[] GenerateHeatmapData(IReadOnlyList<Claim> claims)
        {
            var heatmapPoints = new List<HeatmapPoint>();
            var groupedClaims = claims.GroupBy(c => new { X = c.XCoordinate, Y = c.YCoordinate, Z = c.Depth });

            foreach (var group in groupedClaims)
            {
                var intensity = group.Count() / (float)claims.Count;
                heatmapPoints.Add(new HeatmapPoint
                {
                    X = (float)group.Key.X,
                    Y = (float)group.Key.Y,
                    Z = (float)group.Key.Z,
                    Intensity = intensity,
                    Resource = group.GroupBy(c => c.ResourceType)
                        .OrderByDescending(g => g.Count())
                        .First().Key
                });
            }

            return heatmapPoints.ToArray();
        }
    }
}