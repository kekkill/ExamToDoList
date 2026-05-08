using System.Globalization;
using Client.Application.Interfaces;
using Client.Resources;

namespace Client.Application.Services;

public sealed class LocalizationService : ILocalizationService
{
    public string CurrentCultureName =>
        (Strings.Culture ?? CultureInfo.CurrentUICulture).Name;

    public void ApplyStartupCulture()
    {
        LocalizationManager.ApplyStartupCulture();
    }

    public void Apply(string cultureName)
    {
        LocalizationManager.Apply(cultureName);
    }
}