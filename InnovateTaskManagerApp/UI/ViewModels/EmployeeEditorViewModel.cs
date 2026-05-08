using System.IO;
using Client.Application.Interfaces;
using Client.Application.Models;
using Client.Resources;
using Prism.Commands;
using Prism.Mvvm;

namespace Client.UI.ViewModels;

public sealed class EmployeeEditorViewModel : BindableBase
{
    private readonly IFileDialogService _fileDialogService;
    private readonly byte[]? _currentAvatarBytes;
    private string _name = string.Empty;
    private string _ageText = string.Empty;
    private string _speciality = string.Empty;
    private DateTime? _employmentDate = DateTime.Today;
    private string? _selectedAvatarPath;

    public EmployeeEditorViewModel(
        IFileDialogService fileDialogService,
        EmployeeDetailsModel? employee = null)
    {
        _fileDialogService = fileDialogService;

        EmployeeId = employee?.Id;
        WindowTitle = employee is null
            ? Strings.EmployeeEditor_CreateTitle
            : Strings.EmployeeEditor_EditTitle;

        if (employee is not null)
        {
            Name = employee.Name;
            AgeText = employee.Age.ToString();
            Speciality = employee.Speciality;
            EmploymentDate = employee.EmploymentDate;
            CurrentAvatarUrl = employee.AvatarUrl;
            _currentAvatarBytes = employee.AvatarBytes;
        }

        SelectAvatarCommand = new DelegateCommand(SelectAvatar);
    }

    public int? EmployeeId { get; }

    public string WindowTitle { get; }

    public string? CurrentAvatarUrl { get; }

    public DelegateCommand SelectAvatarCommand { get; }

    public string Name
    {
        get => _name;
        set => SetProperty(ref _name, value);
    }

    public string AgeText
    {
        get => _ageText;
        set => SetProperty(ref _ageText, value);
    }

    public string Speciality
    {
        get => _speciality;
        set => SetProperty(ref _speciality, value);
    }

    public DateTime? EmploymentDate
    {
        get => _employmentDate;
        set => SetProperty(ref _employmentDate, value);
    }

    public string? SelectedAvatarPath
    {
        get => _selectedAvatarPath;
        set
        {
            if (SetProperty(ref _selectedAvatarPath, value))
            {
                RaisePropertyChanged(nameof(SelectedAvatarFileName));
                RaisePropertyChanged(nameof(AvatarPreviewSource));
            }
        }
    }

    public object? AvatarPreviewSource =>
        string.IsNullOrWhiteSpace(SelectedAvatarPath)
            ? _currentAvatarBytes
            : SelectedAvatarPath;

    public string SelectedAvatarFileName =>
        string.IsNullOrWhiteSpace(SelectedAvatarPath)
            ? Strings.Common_NoFileSelected
            : Path.GetFileName(SelectedAvatarPath);

    public bool Validate(out string message)
    {
        if (string.IsNullOrWhiteSpace(Name))
        {
            message = Strings.Validation_EmployeeNameRequired;
            return false;
        }

        if (!int.TryParse(AgeText, out var age))
        {
            message = Strings.Validation_EmployeeAgeMustBeNumber;
            return false;
        }

        if (age <= 0 || age > 120)
        {
            message = Strings.Validation_EmployeeAgeRange;
            return false;
        }

        if (string.IsNullOrWhiteSpace(Speciality))
        {
            message = Strings.Validation_EmployeeSpecialityRequired;
            return false;
        }

        if (!EmploymentDate.HasValue)
        {
            message = Strings.Validation_EmploymentDateRequired;
            return false;
        }

        message = string.Empty;
        return true;
    }

    public SaveEmployeeModel BuildModel()
    {
        return new SaveEmployeeModel
        {
            Name = Name.Trim(),
            Age = int.Parse(AgeText),
            Speciality = Speciality.Trim(),
            EmploymentDate = EmploymentDate!.Value.Date
        };
    }

    private void SelectAvatar()
    {
        var filePath = _fileDialogService.SelectImageFile();

        if (!string.IsNullOrWhiteSpace(filePath))
        {
            SelectedAvatarPath = filePath;
        }
    }
}
