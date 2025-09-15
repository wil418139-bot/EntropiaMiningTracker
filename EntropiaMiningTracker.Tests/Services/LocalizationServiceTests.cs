using EntropiaMiningTracker.Core.Services;
using EntropiaMiningTracker.UI.Services;
using System.Globalization;

namespace EntropiaMiningTracker.Tests.Services
{
    [TestClass]
    public class LocalizationServiceTests
    {
        private ILocalizationService _localizationService;

        [TestInitialize]
        public void Initialize()
        {
            _localizationService = new LocalizationService();
        }

        [TestMethod]
        public void GetString_ExistingKey_ReturnsTranslation()
        {
            // Arrange
            _localizationService.SetCulture("en");
            const string key = "StartMining";

            // Act
            var result = _localizationService.GetString(key);

            // Assert
            Assert.AreEqual("Start Mining", result);
        }

        [TestMethod]
        public void GetString_ExistingKeyInFrench_ReturnsTranslation()
        {
            // Arrange
            _localizationService.SetCulture("fr");
            const string key = "StartMining";

            // Act
            var result = _localizationService.GetString(key);

            // Assert
            Assert.AreEqual("Démarrer le minage", result);
        }

        [TestMethod]
        public void GetString_NonExistentKey_ReturnsKey()
        {
            // Arrange
            const string key = "NonExistentKey";

            // Act
            var result = _localizationService.GetString(key);

            // Assert
            Assert.AreEqual(key, result);
        }

        [TestMethod]
        public void SetCulture_ValidCulture_UpdatesCurrentCulture()
        {
            // Arrange
            var expectedCulture = CultureInfo.GetCultureInfo("fr");

            // Act
            _localizationService.SetCulture("fr");

            // Assert
            Assert.AreEqual(expectedCulture, _localizationService.CurrentCulture);
        }

        [TestMethod]
        public void AvailableCultures_ReturnsExpectedCultures()
        {
            // Act
            var cultures = _localizationService.AvailableCultures;

            // Assert
            CollectionAssert.AreEqual(new[] { "en", "fr" }, cultures);
        }
    }
}