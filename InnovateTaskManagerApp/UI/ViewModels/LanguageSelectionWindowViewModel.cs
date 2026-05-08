using System.Collections.ObjectModel;
using Client.Application.Interfaces;
using Client.Resources;
using Prism.Commands;
using Prism.Mvvm;

namespace Client.UI.ViewModels;

public sealed class LanguageSelectionWindowViewModel : BindableBase
{
    private readonly ILocalizationService _localizationService;
    private readonly IWindowService _windowService;
    private LanguageOption? _selectedLanguage;

    public LanguageSelectionWindowViewModel(
        ILocalizationService localizationService,
        IWindowService windowService)
    {
        _localizationService = localizationService;
        _windowService = windowService;

        Languages = new ReadOnlyCollection<LanguageOption>(
            new List<LanguageOption>
            {
                new(Strings.Common_English, LocalizationManager.EnglishCulture),
                new(Strings.Common_Russian, LocalizationManager.RussianCulture)
            });

        ApplyCommand = new DelegateCommand(ExecuteApply, CanApply);
        CancelCommand = new DelegateCommand(ExecuteCancel);

        SelectedLanguage = Languages.FirstOrDefault(IsCurrentCulture) ?? Languages[0];
    }

    public event Action? RequestClose;

    public IReadOnlyList<LanguageOption> Languages { get; }

    public LanguageOption? SelectedLanguage
    {
        get => _selectedLanguage;
        set
        {
            if (SetProperty(ref _selectedLanguage, value))
            {
                ApplyCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public DelegateCommand ApplyCommand { get; }

    public DelegateCommand CancelCommand { get; }

    private bool CanApply()
    {
        return SelectedLanguage is not null;
    }

    private void ExecuteApply()
    {
        if (SelectedLanguage is null)
        {
            return;
        }

        _localizationService.Apply(SelectedLanguage.CultureName);
        _windowService.OpenLoginWindow();

        RequestClose?.Invoke();
    }

    private void ExecuteCancel()
    {
        RequestClose?.Invoke();
    }

    private bool IsCurrentCulture(LanguageOption language)
    {
        return _localizationService.CurrentCultureName.StartsWith(
            language.CultureName[..2],
            StringComparison.OrdinalIgnoreCase);
    }
}

public sealed record LanguageOption(string DisplayName, string CultureName);