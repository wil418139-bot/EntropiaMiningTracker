using System.Globalization;

namespace EntropiaMiningTracker.Core.Services
{
    public interface ILocalizationService
    {
        string GetString(string key);
        CultureInfo CurrentCulture { get; }
        void SetCulture(string cultureName);
        string[] AvailableCultures { get; }
    }
}