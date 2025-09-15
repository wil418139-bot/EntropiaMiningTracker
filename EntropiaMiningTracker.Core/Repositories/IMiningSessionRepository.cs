using EntropiaMiningTracker.Core.Models;

namespace EntropiaMiningTracker.Core.Repositories
{
    public interface IMiningSessionRepository
    {
        Task<List<MiningSession>> GetAllAsync();
        Task<MiningSession?> GetByIdAsync(int id);
        Task<MiningSession> AddAsync(MiningSession session);
        Task UpdateAsync(MiningSession session);
        Task DeleteAsync(int id);
        Task<List<MiningSession>> GetActiveSessions();
    }
}