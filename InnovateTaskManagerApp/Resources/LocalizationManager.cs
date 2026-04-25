    using System.Globalization;

namespace Client.Resources
{
    public static class LocalizationManager
    {
        public const string EnglishCulture = "en-US";
        public const string RussianCulture = "ru-RU";

        public static void ApplyStartupCulture()
        {
            string cultureName =
                CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.Equals("ru", StringComparison.OrdinalIgnoreCase)
                    ? RussianCulture
                    : EnglishCulture;

            Apply(cultureName);
        }

        public static void Apply(string cultureName)
        {
            CultureInfo culture = new CultureInfo(cultureName);

            Strings.Culture = culture;
            CultureInfo.DefaultThreadCurrentCulture = culture;
            CultureInfo.DefaultThreadCurrentUICulture = culture;
            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = culture;
        }
    }
}