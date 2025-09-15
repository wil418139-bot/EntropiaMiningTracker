using EntropiaMiningTracker.Core.Models;
using EntropiaMiningTracker.Core.Services;
using EntropiaMiningTracker.Database.Repositories;
using EntropiaMiningTracker.OCR.Services;
using Moq;

namespace EntropiaMiningTracker.Tests.Services
{
    [TestClass]
    public class ClaimServiceTests
    {
        private Mock<IClaimRepository> _claimRepositoryMock;
        private Mock<ClaimDetectionService> _claimDetectionServiceMock;
        private IClaimService _claimService;

        [TestInitialize]
        public void Initialize()
        {
            _claimRepositoryMock = new Mock<IClaimRepository>();
            _claimDetectionServiceMock = new Mock<ClaimDetectionService>();
            _claimService = new ClaimService(_claimRepositoryMock.Object, _claimDetectionServiceMock.Object);
        }

        [TestMethod]
        public async Task GetAllClaimsAsync_CallsRepository()
        {
            // Arrange
            var claims = new List<ClaimInfo>
            {
                new ClaimInfo
                {
                    Resource = "Iron",
                    Size = 123,
                    Location = new Position(1, 2, 3),
                    DetectedAt = DateTime.UtcNow,
                    ImagePath = "test1.png",
                    IsVerified = false
                }
            };

            _claimRepositoryMock.Setup(x => x.GetAllAsync())
                .ReturnsAsync(claims);

            // Act
            var result = await _claimService.GetAllClaimsAsync();

            // Assert
            Assert.AreEqual(claims.Count, result.Count);
            _claimRepositoryMock.Verify(x => x.GetAllAsync(), Times.Once);
        }

        [TestMethod]
        public async Task GetClaimsByMiningSessionAsync_CallsRepository()
        {
            // Arrange
            const int miningSessionId = 1;
            var claims = new List<ClaimInfo>
            {
                new ClaimInfo
                {
                    Resource = "Iron",
                    Size = 123,
                    Location = new Position(1, 2, 3),
                    DetectedAt = DateTime.UtcNow,
                    ImagePath = "test1.png",
                    IsVerified = false
                }
            };

            _claimRepositoryMock.Setup(x => x.GetByMiningSessionAsync(miningSessionId))
                .ReturnsAsync(claims);

            // Act
            var result = await _claimService.GetClaimsByMiningSessionAsync(miningSessionId);

            // Assert
            Assert.AreEqual(claims.Count, result.Count);
            _claimRepositoryMock.Verify(x => x.GetByMiningSessionAsync(miningSessionId), Times.Once);
        }

        [TestMethod]
        public async Task VerifyClaimAsync_ExistingClaim_UpdatesAndReturnsTrue()
        {
            // Arrange
            const int claimId = 1;
            var claim = new ClaimInfo
            {
                Resource = "Iron",
                Size = 123,
                Location = new Position(1, 2, 3),
                DetectedAt = DateTime.UtcNow,
                ImagePath = "test1.png",
                IsVerified = false
            };

            _claimRepositoryMock.Setup(x => x.GetByIdAsync(claimId))
                .ReturnsAsync(claim);
            _claimRepositoryMock.Setup(x => x.UpdateAsync(claimId, It.IsAny<ClaimInfo>()))
                .ReturnsAsync(true);

            // Act
            var result = await _claimService.VerifyClaimAsync(claimId);

            // Assert
            Assert.IsTrue(result);
            _claimRepositoryMock.Verify(x => x.UpdateAsync(claimId, It.Is<ClaimInfo>(c => c.IsVerified)), Times.Once);
        }

        [TestMethod]
        public async Task VerifyClaimAsync_NonExistentClaim_ReturnsFalse()
        {
            // Arrange
            const int claimId = 1;
            _claimRepositoryMock.Setup(x => x.GetByIdAsync(claimId))
                .ReturnsAsync((ClaimInfo?)null);

            // Act
            var result = await _claimService.VerifyClaimAsync(claimId);

            // Assert
            Assert.IsFalse(result);
            _claimRepositoryMock.Verify(x => x.UpdateAsync(It.IsAny<int>(), It.IsAny<ClaimInfo>()), Times.Never);
        }

        [TestMethod]
        public void StartClaimDetection_StartsDetectionService()
        {
            // Act
            _claimService.StartClaimDetection();

            // Assert
            _claimDetectionServiceMock.Verify(x => x.StartDetection(), Times.Once);
        }

        [TestMethod]
        public void StopClaimDetection_StopsDetectionService()
        {
            // Act
            _claimService.StopClaimDetection();

            // Assert
            _claimDetectionServiceMock.Verify(x => x.StopDetection(), Times.Once);
        }

        [TestMethod]
        public async Task OnClaimDetected_SavesClaimAndRaisesEvent()
        {
            // Arrange
            var detectedClaim = new ClaimInfo
            {
                Resource = "Iron",
                Size = 123,
                Location = new Position(1, 2, 3),
                DetectedAt = DateTime.UtcNow,
                ImagePath = "test1.png",
                IsVerified = false
            };

            var savedClaim = new ClaimInfo
            {
                Resource = detectedClaim.Resource,
                Size = detectedClaim.Size,
                Location = detectedClaim.Location,
                DetectedAt = detectedClaim.DetectedAt,
                ImagePath = detectedClaim.ImagePath,
                IsVerified = detectedClaim.IsVerified
            };

            var eventRaised = false;
            ClaimInfo? raisedClaim = null;

            _claimRepositoryMock.Setup(x => x.AddAsync(detectedClaim, null))
                .ReturnsAsync(savedClaim);

            _claimService.ClaimDetected += (s, c) =>
            {
                eventRaised = true;
                raisedClaim = c;
            };

            // Act
            _claimDetectionServiceMock.Raise(x => x.ClaimDetected += null, this, detectedClaim);

            // Wait for async operation to complete
            await Task.Delay(100);

            // Assert
            Assert.IsTrue(eventRaised);
            Assert.IsNotNull(raisedClaim);
            Assert.AreEqual(savedClaim.Resource, raisedClaim.Resource);
            _claimRepositoryMock.Verify(x => x.AddAsync(It.Is<ClaimInfo>(c => c.Resource == detectedClaim.Resource), null), Times.Once);
        }
    }
}