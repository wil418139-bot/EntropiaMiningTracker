using System.Text.Json;
using EntropiaMiningTracker.Core.Services;

namespace EntropiaMiningTracker.UI.Services
{
    public class SettingsService : ISettingsService
    {
        private AppSettings _settings;
        private readonly string _settingsPath;
        private readonly ILocalizationService _localizationService;

        public SettingsService(ILocalizationService localizationService)
        {
            _localizationService = localizationService;
            _settingsPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "EntropiaMiningTracker",
                "settings.json"
            );
            _settings = new AppSettings();
            LoadSettings();
        }

        public string Language
        {
            get => _settings.Language;
            set
            {
                _settings.Language = value;
                _localizationService.SetCulture(value);
            }
        }

        public string Theme
        {
            get => _settings.Theme;
            set => _settings.Theme = value;
        }

        public void SaveSettings()
        {
            var directory = Path.GetDirectoryName(_settingsPath);
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory!);
            }

            var json = JsonSerializer.Serialize(_settings);
            File.WriteAllText(_settingsPath, json);
        }

        public void LoadSettings()
        {
            if (File.Exists(_settingsPath))
            {
                var json = File.ReadAllText(_settingsPath);
                _settings = JsonSerializer.Deserialize<AppSettings>(json) ?? new AppSettings();
                _localizationService.SetCulture(_settings.Language);
            }
            else
            {
                _settings = new AppSettings();
                SaveSettings();
            }
        }
    }
}