using Client.Application.Interfaces;
using Prism.Commands;
using Prism.Mvvm;

namespace Client.UI.ViewModels;

public sealed class RegisterWindowViewModel : BindableBase
{
    private readonly IAuthClient _authClient;
    private readonly IMessageBoxService _messageBoxService;

    private string _email = string.Empty;
    private string _name = string.Empty;
    private string _ageText = string.Empty;
    private string _speciality = string.Empty;
    private DateTime? _employmentDate = DateTime.Today;
    private string _password = string.Empty;
    private string _confirmPassword = string.Empty;
    private bool _isBusy;

    public RegisterWindowViewModel(
        IAuthClient authClient,
        IMessageBoxService messageBoxService)
    {
        _authClient = authClient;
        _messageBoxService = messageBoxService;

        RegisterCommand = new DelegateCommand(async () => await ExecuteRegisterAsync());
    }

    public event Action? RequestClose;

    public string Email
    {
        get => _email;
        set => SetProperty(ref _email, value);
    }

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

    public string Password
    {
        get => _password;
        set => SetProperty(ref _password, value);
    }

    public string ConfirmPassword
    {
        get => _confirmPassword;
        set => SetProperty(ref _confirmPassword, value);
    }

    public bool IsBusy
    {
        get => _isBusy;
        set => SetProperty(ref _isBusy, value);
    }

    public DelegateCommand RegisterCommand { get; }

    private async Task ExecuteRegisterAsync()
    {
        if (IsBusy)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(Email))
        {
            _messageBoxService.ShowError("Enter email.", "Registration");
            return;
        }

        if (string.IsNullOrWhiteSpace(Name))
        {
            _messageBoxService.ShowError("Enter employee name.", "Registration");
            return;
        }

        if (!int.TryParse(AgeText, out var age))
        {
            _messageBoxService.ShowError("Age must be a number.", "Registration");
            return;
        }

        if (age <= 0 || age > 120)
        {
            _messageBoxService.ShowError("Age must be between 1 and 120.", "Registration");
            return;
        }

        if (string.IsNullOrWhiteSpace(Speciality))
        {
            _messageBoxService.ShowError("Enter speciality.", "Registration");
            return;
        }

        if (!EmploymentDate.HasValue)
        {
            _messageBoxService.ShowError("Select employment date.", "Registration");
            return;
        }

        if (string.IsNullOrWhiteSpace(Password))
        {
            _messageBoxService.ShowError("Enter password.", "Registration");
            return;
        }

        if (Password != ConfirmPassword)
        {
            _messageBoxService.ShowError("Password confirmation does not match.", "Registration");
            return;
        }

        try
        {
            IsBusy = true;

            await _authClient.RegisterAsync(
                Email.Trim(),
                Password,
                ConfirmPassword,
                Name.Trim(),
                age,
                Speciality.Trim(),
                EmploymentDate.Value.Date);

            _messageBoxService.ShowInfo("Worker account was registered. You can log in now.", "Registration");
            RequestClose?.Invoke();
        }
        catch (Exception ex)
        {
            _messageBoxService.ShowError(ex.Message, "Registration");
        }
        finally
        {
            IsBusy = false;
        }
    }
}