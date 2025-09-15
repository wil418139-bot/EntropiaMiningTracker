using EntropiaMiningTracker.Core.Models;
using EntropiaMiningTracker.Database.Data;
using EntropiaMiningTracker.Database.Entities;
using EntropiaMiningTracker.Database.Repositories;
using Microsoft.EntityFrameworkCore;

namespace EntropiaMiningTracker.Tests.Repositories
{
    [TestClass]
    public class ClaimRepositoryTests
    {
        private MiningTrackerDbContext _context;
        private IClaimRepository _repository;

        [TestInitialize]
        public void Initialize()
        {
            var options = new DbContextOptionsBuilder<MiningTrackerDbContext>()
                .UseInMemoryDatabase(databaseName: $"MiningTrackerDb_{Guid.NewGuid()}")
                .Options;

            _context = new MiningTrackerDbContext(options);
            _repository = new ClaimRepository(_context);
        }

        [TestCleanup]
        public void Cleanup()
        {
            _context.Dispose();
        }

        [TestMethod]
        public async Task AddAsync_WithValidClaim_ReturnsSavedClaim()
        {
            // Arrange
            var claim = new ClaimInfo
            {
                Resource = "Iron",
                Size = 123,
                Location = new Position(1, 2, 3),
                DetectedAt = DateTime.UtcNow,
                ImagePath = "test.png",
                IsVerified = false
            };

            // Act
            var result = await _repository.AddAsync(claim);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(claim.Resource, result.Resource);
            Assert.AreEqual(claim.Size, result.Size);
            Assert.AreEqual(claim.Location.X, result.Location.X);
            Assert.AreEqual(claim.Location.Y, result.Location.Y);
            Assert.AreEqual(claim.Location.Z, result.Location.Z);
            Assert.AreEqual(claim.ImagePath, result.ImagePath);
            Assert.AreEqual(claim.IsVerified, result.IsVerified);
        }

        [TestMethod]
        public async Task GetAllAsync_WithMultipleClaims_ReturnsAllClaims()
        {
            // Arrange
            var claims = new List<ClaimEntity>
            {
                new ClaimEntity
                {
                    Resource = "Iron",
                    Size = 123,
                    PositionX = 1,
                    PositionY = 2,
                    PositionZ = 3,
                    DetectedAt = DateTime.UtcNow,
                    ImagePath = "test1.png",
                    IsVerified = false
                },
                new ClaimEntity
                {
                    Resource = "Gold",
                    Size = 456,
                    PositionX = 4,
                    PositionY = 5,
                    PositionZ = 6,
                    DetectedAt = DateTime.UtcNow,
                    ImagePath = "test2.png",
                    IsVerified = true
                }
            };

            await _context.Claims.AddRangeAsync(claims);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.GetAllAsync();

            // Assert
            Assert.AreEqual(2, result.Count);
            Assert.IsTrue(result.Any(c => c.Resource == "Iron"));
            Assert.IsTrue(result.Any(c => c.Resource == "Gold"));
        }

        [TestMethod]
        public async Task GetByMiningSessionAsync_WithValidId_ReturnsSessionClaims()
        {
            // Arrange
            var miningSessionId = 1;
            var claims = new List<ClaimEntity>
            {
                new ClaimEntity
                {
                    Resource = "Iron",
                    Size = 123,
                    PositionX = 1,
                    PositionY = 2,
                    PositionZ = 3,
                    DetectedAt = DateTime.UtcNow,
                    ImagePath = "test1.png",
                    IsVerified = false,
                    MiningSessionId = miningSessionId
                },
                new ClaimEntity
                {
                    Resource = "Gold",
                    Size = 456,
                    PositionX = 4,
                    PositionY = 5,
                    PositionZ = 6,
                    DetectedAt = DateTime.UtcNow,
                    ImagePath = "test2.png",
                    IsVerified = true,
                    MiningSessionId = 2
                }
            };

            await _context.Claims.AddRangeAsync(claims);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.GetByMiningSessionAsync(miningSessionId);

            // Assert
            Assert.AreEqual(1, result.Count);
            Assert.AreEqual("Iron", result[0].Resource);
        }

        [TestMethod]
        public async Task UpdateAsync_WithValidId_UpdatesClaim()
        {
            // Arrange
            var entity = new ClaimEntity
            {
                Resource = "Iron",
                Size = 123,
                PositionX = 1,
                PositionY = 2,
                PositionZ = 3,
                DetectedAt = DateTime.UtcNow,
                ImagePath = "test.png",
                IsVerified = false
            };

            await _context.Claims.AddAsync(entity);
            await _context.SaveChangesAsync();

            var updatedClaim = new ClaimInfo
            {
                Resource = "Gold",
                Size = 456,
                Location = new Position(4, 5, 6),
                DetectedAt = DateTime.UtcNow,
                ImagePath = "updated.png",
                IsVerified = true
            };

            // Act
            var result = await _repository.UpdateAsync(entity.Id, updatedClaim);

            // Assert
            Assert.IsTrue(result);
            var updated = await _context.Claims.FindAsync(entity.Id);
            Assert.IsNotNull(updated);
            Assert.AreEqual("Gold", updated.Resource);
            Assert.AreEqual(456, updated.Size);
            Assert.AreEqual(4, updated.PositionX);
            Assert.AreEqual(5, updated.PositionY);
            Assert.AreEqual(6, updated.PositionZ);
            Assert.AreEqual("updated.png", updated.ImagePath);
            Assert.IsTrue(updated.IsVerified);
        }

        [TestMethod]
        public async Task DeleteAsync_WithValidId_RemovesClaim()
        {
            // Arrange
            var entity = new ClaimEntity
            {
                Resource = "Iron",
                Size = 123,
                PositionX = 1,
                PositionY = 2,
                PositionZ = 3,
                DetectedAt = DateTime.UtcNow,
                ImagePath = "test.png",
                IsVerified = false
            };

            await _context.Claims.AddAsync(entity);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.DeleteAsync(entity.Id);

            // Assert
            Assert.IsTrue(result);
            var deleted = await _context.Claims.FindAsync(entity.Id);
            Assert.IsNull(deleted);
        }
    }
}