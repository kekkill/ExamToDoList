namespace Client.Application.Interfaces;

public interface ILocalizationService
{
    string CurrentCultureName { get; }

    void ApplyStartupCulture();

    void Apply(string cultureName);
}