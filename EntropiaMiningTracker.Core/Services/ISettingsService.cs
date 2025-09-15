using System.Text.Json;

namespace EntropiaMiningTracker.Core.Services
{
    public interface ISettingsService
    {
        string Language { get; set; }
        string Theme { get; set; }
        void SaveSettings();
        void LoadSettings();
    }

    public class AppSettings
    {
        public string Language { get; set; } = "en";
        public string Theme { get; set; } = "Light";
    }
}