using System.Globalization;
using System.Resources;

namespace EntropiaMiningTracker.UI.Services
{
    public class LocalizationService : EntropiaMiningTracker.Core.Services.ILocalizationService
    {
        private readonly ResourceManager _resourceManager;
        private CultureInfo _currentCulture;

        public LocalizationService()
        {
            _resourceManager = new ResourceManager("EntropiaMiningTracker.UI.Resources.Strings", typeof(LocalizationService).Assembly);
            _currentCulture = CultureInfo.CurrentCulture;
        }

        public CultureInfo CurrentCulture => _currentCulture;

        public string GetString(string key)
        {
            try
            {
                return _resourceManager.GetString(key, _currentCulture) ?? key;
            }
            catch
            {
                return key;
            }
        }

        public void SetCulture(string cultureName)
        {
            _currentCulture = CultureInfo.GetCultureInfo(cultureName);
            Thread.CurrentThread.CurrentUICulture = _currentCulture;
            Thread.CurrentThread.CurrentCulture = _currentCulture;
        }

        public string[] AvailableCultures => new[] { "en", "fr" };
    }
}