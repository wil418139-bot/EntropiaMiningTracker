using EntropiaMiningTracker.Core.Services;
using EntropiaMiningTracker.UI.Services;
using Moq;

namespace EntropiaMiningTracker.Tests.Services
{
    [TestClass]
    public class SettingsServiceTests
    {
        private Mock<ILocalizationService> _localizationServiceMock;
        private ISettingsService _settingsService;
        private readonly string _testSettingsPath;

        public SettingsServiceTests()
        {
            _testSettingsPath = Path.Combine(
                Path.GetTempPath(),
                "EntropiaMiningTrackerTests",
                "settings.json"
            );
        }

        [TestInitialize]
        public void Initialize()
        {
            _localizationServiceMock = new Mock<ILocalizationService>();
            _settingsService = new SettingsService(_localizationServiceMock.Object);

            // Clean up any existing test settings
            if (File.Exists(_testSettingsPath))
            {
                File.Delete(_testSettingsPath);
            }
        }

        [TestCleanup]
        public void Cleanup()
        {
            if (File.Exists(_testSettingsPath))
            {
                File.Delete(_testSettingsPath);
            }
        }

        [TestMethod]
        public void Constructor_CreatesDefaultSettings()
        {
            // Assert
            Assert.AreEqual("en", _settingsService.Language);
            Assert.AreEqual("Light", _settingsService.Theme);
        }

        [TestMethod]
        public void Language_SetValue_UpdatesSettingsAndCallsLocalizationService()
        {
            // Arrange
            const string newLanguage = "fr";

            // Act
            _settingsService.Language = newLanguage;

            // Assert
            Assert.AreEqual(newLanguage, _settingsService.Language);
            _localizationServiceMock.Verify(x => x.SetCulture(newLanguage), Times.Once);
        }

        [TestMethod]
        public void Theme_SetValue_UpdatesSettings()
        {
            // Arrange
            const string newTheme = "Dark";

            // Act
            _settingsService.Theme = newTheme;

            // Assert
            Assert.AreEqual(newTheme, _settingsService.Theme);
        }

        [TestMethod]
        public void SaveSettings_CreatesFile()
        {
            // Arrange
            const string expectedLanguage = "fr";
            const string expectedTheme = "Dark";
            _settingsService.Language = expectedLanguage;
            _settingsService.Theme = expectedTheme;

            // Act
            _settingsService.SaveSettings();

            // Assert
            Assert.IsTrue(File.Exists(_testSettingsPath));
            string json = File.ReadAllText(_testSettingsPath);
            Assert.IsTrue(json.Contains(expectedLanguage));
            Assert.IsTrue(json.Contains(expectedTheme));
        }

        [TestMethod]
        public void LoadSettings_FileExists_LoadsSettings()
        {
            // Arrange
            const string expectedLanguage = "fr";
            const string expectedTheme = "Dark";
            File.WriteAllText(_testSettingsPath, $"{{\"Language\":\"{expectedLanguage}\",\"Theme\":\"{expectedTheme}\"}}");

            // Act
            _settingsService.LoadSettings();

            // Assert
            Assert.AreEqual(expectedLanguage, _settingsService.Language);
            Assert.AreEqual(expectedTheme, _settingsService.Theme);
            _localizationServiceMock.Verify(x => x.SetCulture(expectedLanguage), Times.Once);
        }
    }
}