using System;
using System.Threading.Tasks;
using EntropiaMiningTracker.Core.Models;
using EntropiaMiningTracker.Core.Repositories;

namespace EntropiaMiningTracker.Core.Services
{
    public interface IClaimService
    {
        event EventHandler<Claim>? ClaimDetected;
        Task<List<Claim>> GetAllClaimsAsync();
        Task<List<Claim>> GetClaimsByMiningSessionAsync(int miningSessionId);
        Task<bool> VerifyClaimAsync(int claimId);
        Task<Claim> SaveClaimAsync(Claim claim);
        void StartClaimDetection();
        void StopClaimDetection();
    }

    public class ClaimService : IClaimService
    {
        private readonly IClaimRepository _claimRepository;
        private readonly IClaimDetectionService _claimDetectionService;

        public event EventHandler<Claim>? ClaimDetected;

        public ClaimService(IClaimRepository claimRepository, IClaimDetectionService claimDetectionService)
        {
            _claimRepository = claimRepository;
            _claimDetectionService = claimDetectionService;
            _claimDetectionService.ClaimDetected += OnClaimDetected;
        }

        public async Task<List<Claim>> GetAllClaimsAsync()
        {
            return await _claimRepository.GetAllAsync();
        }

        public async Task<List<Claim>> GetClaimsByMiningSessionAsync(int miningSessionId)
        {
            return await _claimRepository.GetBySessionIdAsync(miningSessionId);
        }

        public async Task<bool> VerifyClaimAsync(int claimId)
        {
            var claim = await _claimRepository.GetByIdAsync(claimId);
            if (claim == null)
            {
                return false;
            }

            claim.IsVerified = true;
            await _claimRepository.UpdateAsync(claim);
            return true;
        }

        public async Task<Claim> SaveClaimAsync(Claim claim)
        {
            return await _claimRepository.AddAsync(claim);
        }

        public void StartClaimDetection()
        {
            _claimDetectionService.StartDetection();
        }

        public void StopClaimDetection()
        {
            _claimDetectionService.StopDetection();
        }

        private async void OnClaimDetected(object? sender, Claim claim)
        {
            var savedClaim = await SaveClaimAsync(claim);
            ClaimDetected?.Invoke(this, savedClaim);
        }
    }
}