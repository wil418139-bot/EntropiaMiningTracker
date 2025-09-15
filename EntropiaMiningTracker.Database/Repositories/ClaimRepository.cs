using EntropiaMiningTracker.Core.Models;
using EntropiaMiningTracker.Database.Data;
using EntropiaMiningTracker.Database.Models;
using EntropiaMiningTracker.Database.Entities;
using Microsoft.EntityFrameworkCore;
using System.Runtime.Versioning;

namespace EntropiaMiningTracker.Database.Repositories
{
    [SupportedOSPlatform("windows")]
    public interface IClaimRepository
    {
        Task<List<ClaimInfo>> GetAllAsync();
        Task<List<ClaimInfo>> GetByMiningSessionAsync(int miningSessionId);
        Task<ClaimInfo?> GetByIdAsync(int id);
        Task<ClaimInfo> AddAsync(ClaimInfo claim, int? miningSessionId = null);
        Task<bool> UpdateAsync(int id, ClaimInfo claim);
        Task<bool> DeleteAsync(int id);
    }

    [SupportedOSPlatform("windows")]
    public class ClaimRepository : IClaimRepository
    {
        private readonly MiningTrackerDbContext _context;

        public ClaimRepository(MiningTrackerDbContext context)
        {
            _context = context;
        }

        public async Task<List<ClaimInfo>> GetAllAsync()
        {
            var entities = await _context.Claims.ToListAsync();
            return entities.Select(e => e.ToModel()).ToList();
        }

        public async Task<List<ClaimInfo>> GetByMiningSessionAsync(int miningSessionId)
        {
            var entities = await _context.Claims
                .Where(c => c.MiningSessionId == miningSessionId)
                .ToListAsync();
            return entities.Select(e => e.ToModel()).ToList();
        }

        public async Task<ClaimInfo?> GetByIdAsync(int id)
        {
            var entity = await _context.Claims.FindAsync(id);
            return entity?.ToModel();
        }

        public async Task<ClaimInfo> AddAsync(ClaimInfo claim, int? miningSessionId = null)
        {
            var entity = new ClaimEntity
            {
                Resource = claim.Resource,
                Size = claim.Size,
                PositionX = (decimal)claim.Location.X,
                PositionY = (decimal)claim.Location.Y,
                PositionZ = (decimal)claim.Location.Z,
                ImagePath = claim.ImagePath,
                IsVerified = claim.IsVerified,
                MiningSessionId = miningSessionId
            };

            _context.Claims.Add(entity);
            await _context.SaveChangesAsync();

            return entity.ToModel();
        }

        public async Task<bool> UpdateAsync(int id, ClaimInfo claim)
        {
            var entity = await _context.Claims.FindAsync(id);
            if (entity == null)
            {
                return false;
            }

            entity.Resource = claim.Resource;
            entity.Size = claim.Size;
            entity.PositionX = (decimal)claim.Location.X;
            entity.PositionY = (decimal)claim.Location.Y;
            entity.PositionZ = (decimal)claim.Location.Z;
            entity.ImagePath = claim.ImagePath;
            entity.IsVerified = claim.IsVerified;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.Claims.FindAsync(id);
            if (entity == null)
            {
                return false;
            }

            _context.Claims.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}