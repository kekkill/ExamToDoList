using System.Globalization;

namespace Client.Resources
{
    public static class ComfortLocalization
    {
        public static string Get(string key)
        {
            if (string.IsNullOrWhiteSpace(key))
            {
                return string.Empty;
            }

            string? value = Strings.ResourceManager.GetString(key, Strings.Culture ?? CultureInfo.CurrentUICulture);
            return value ?? key;
        }
    }
}