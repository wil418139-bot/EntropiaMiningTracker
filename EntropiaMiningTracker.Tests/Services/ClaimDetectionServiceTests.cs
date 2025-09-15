using EntropiaMiningTracker.Core.Models;
using EntropiaMiningTracker.Core.Services;
using EntropiaMiningTracker.OCR.Services;
using Moq;
using System.Drawing;

namespace EntropiaMiningTracker.Tests.Services
{
    [TestClass]
    public class ClaimDetectionServiceTests
    {
        private Mock<IOcrService> _ocrServiceMock;
        private Mock<IScreenCaptureService> _screenCaptureServiceMock;
        private Mock<IPositionDetectionService> _positionServiceMock;
        private ClaimDetectionService _claimDetectionService;
        private readonly string _testImagePath = "test.png";

        [TestInitialize]
        public void Initialize()
        {
            _ocrServiceMock = new Mock<IOcrService>();
            _screenCaptureServiceMock = new Mock<IScreenCaptureService>();
            _positionServiceMock = new Mock<IPositionDetectionService>();

            _claimDetectionService = new ClaimDetectionService(
                _ocrServiceMock.Object,
                _screenCaptureServiceMock.Object,
                _positionServiceMock.Object);
        }

        [TestMethod]
        public async Task DetectClaimAsync_WithValidText_ReturnsClaimInfo()
        {
            // Arrange
            string ocrText = "Iron Claim Size: 123";
            var expectedPosition = new Position(1, 2, 3);
            
            _ocrServiceMock.Setup(x => x.RecognizeTextAsync(_testImagePath))
                .ReturnsAsync(ocrText);
            
            _positionServiceMock.SetupGet(x => x.CurrentPosition)
                .Returns(expectedPosition);

            // Act
            var claim = await _claimDetectionService.DetectClaimAsync(_testImagePath);

            // Assert
            Assert.IsNotNull(claim);
            Assert.AreEqual("Iron", claim.Resource);
            Assert.AreEqual(123, claim.Size);
            Assert.AreEqual(expectedPosition, claim.Location);
            Assert.AreEqual(_testImagePath, claim.ImagePath);
            Assert.IsFalse(claim.IsVerified);
        }

        [TestMethod]
        public async Task DetectClaimAsync_WithInvalidText_ReturnsNull()
        {
            // Arrange
            string ocrText = "Some random text without claim information";
            
            _ocrServiceMock.Setup(x => x.RecognizeTextAsync(_testImagePath))
                .ReturnsAsync(ocrText);

            // Act
            var claim = await _claimDetectionService.DetectClaimAsync(_testImagePath);

            // Assert
            Assert.IsNull(claim);
        }

        [TestMethod]
        public async Task DetectClaimAsync_WithNullPosition_UsesDefaultPosition()
        {
            // Arrange
            string ocrText = "Iron Claim Size: 123";
            
            _ocrServiceMock.Setup(x => x.RecognizeTextAsync(_testImagePath))
                .ReturnsAsync(ocrText);
            
            _positionServiceMock.SetupGet(x => x.CurrentPosition)
                .Returns((Position)null);

            // Act
            var claim = await _claimDetectionService.DetectClaimAsync(_testImagePath);

            // Assert
            Assert.IsNotNull(claim);
            Assert.AreEqual(0, claim.Location.X);
            Assert.AreEqual(0, claim.Location.Y);
            Assert.AreEqual(0, claim.Location.Z);
        }

        [TestMethod]
        public async Task DetectClaimAsync_WithAlternativeFormat_ReturnsClaimInfo()
        {
            // Arrange
            string ocrText = "Gold Claim - Size 456";
            
            _ocrServiceMock.Setup(x => x.RecognizeTextAsync(_testImagePath))
                .ReturnsAsync(ocrText);

            // Act
            var claim = await _claimDetectionService.DetectClaimAsync(_testImagePath);

            // Assert
            Assert.IsNotNull(claim);
            Assert.AreEqual("Gold", claim.Resource);
            Assert.AreEqual(456, claim.Size);
        }

        [TestMethod]
        public void StartDetection_TriggersScanningAndRaisesEvent()
        {
            // Arrange
            var eventRaised = false;
            var testBitmap = new Bitmap(100, 100);
            var testClaim = new ClaimInfo
            {
                Resource = "Iron",
                Size = 123,
                Location = new Position(0, 0, 0),
                IsVerified = false,
                ImagePath = _testImagePath
            };

            _screenCaptureServiceMock.Setup(x => x.CaptureGameWindow())
                .Returns(testBitmap);

            _claimDetectionService.ClaimDetected += (s, claim) =>
            {
                eventRaised = true;
                Assert.AreEqual("Iron", claim.Resource);
            };

            _ocrServiceMock.Setup(x => x.RecognizeTextAsync(It.IsAny<string>()))
                .ReturnsAsync("Iron Claim Size: 123");

            // Act
            _claimDetectionService.StartDetection();

            // Give some time for the async detection loop to run
            Thread.Sleep(2000);

            _claimDetectionService.StopDetection();

            // Assert
            Assert.IsTrue(eventRaised);
        }

        [TestMethod]
        public void StartDetection_WhenAlreadyStarted_DoesNotStartAgain()
        {
            // Arrange
            var eventCount = 0;
            var testBitmap = new Bitmap(100, 100);

            _screenCaptureServiceMock.Setup(x => x.CaptureGameWindow())
                .Returns(testBitmap);

            _claimDetectionService.ClaimDetected += (s, claim) => eventCount++;

            _ocrServiceMock.Setup(x => x.RecognizeTextAsync(It.IsAny<string>()))
                .ReturnsAsync("Iron Claim Size: 123");

            // Act
            _claimDetectionService.StartDetection();
            _claimDetectionService.StartDetection(); // Second call should be ignored

            // Give some time for the async detection loop to run
            Thread.Sleep(2000);

            _claimDetectionService.StopDetection();

            // Assert
            Assert.IsTrue(eventCount <= 2); // Allow for 1-2 events due to timing
        }
    }
}