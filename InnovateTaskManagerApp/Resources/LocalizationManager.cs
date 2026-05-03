using System.Globalization;
using System.Threading;
using System.Windows;
using System.Windows.Markup;

namespace Client.Resources;

public static class LocalizationManager
{
    public const string EnglishCulture = "en-US";
    public const string RussianCulture = "ru-RU";

    public static CultureInfo CurrentCulture { get; private set; } =
        CultureInfo.CurrentUICulture;

    public static void ApplyStartupCulture()
    {
        string cultureName = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.Equals(
            "ru",
            StringComparison.OrdinalIgnoreCase)
            ? RussianCulture
            : EnglishCulture;

        Apply(cultureName);
    }

    public static void Apply(string cultureName)
    {
        var culture = new CultureInfo(cultureName);

        CurrentCulture = culture;
        Strings.Culture = culture;

        CultureInfo.DefaultThreadCurrentCulture = culture;
        CultureInfo.DefaultThreadCurrentUICulture = culture;

        Thread.CurrentThread.CurrentCulture = culture;
        Thread.CurrentThread.CurrentUICulture = culture;
    }

    public static void ApplyToWindow(Window window)
    {
        window.Language = XmlLanguage.GetLanguage(CurrentCulture.IetfLanguageTag);
    }
}