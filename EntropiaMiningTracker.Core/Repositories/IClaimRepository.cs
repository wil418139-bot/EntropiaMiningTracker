using EntropiaMiningTracker.Core.Models;

namespace EntropiaMiningTracker.Core.Repositories
{
    public interface IClaimRepository
    {
        Task<List<Claim>> GetAllAsync();
        Task<Claim?> GetByIdAsync(int id);
        Task<Claim> AddAsync(Claim claim);
        Task UpdateAsync(Claim claim);
        Task DeleteAsync(int id);
        Task<List<Claim>> GetBySessionIdAsync(int sessionId);
    }
}