using Client.Application.Interfaces;
using Prism.Commands;
using Prism.Mvvm;

namespace Client.UI.ViewModels;

public sealed class LoginWindowViewModel : BindableBase
{
    private readonly IAuthClient _authClient;
    private readonly IMessageBoxService _messageBoxService;
    private readonly IWindowService _windowService;

    private string _email = "admin@company.com";
    private string _password = string.Empty;
    private bool _isBusy;

    public LoginWindowViewModel(
        IAuthClient authClient,
        IMessageBoxService messageBoxService,
        IWindowService windowService)
    {
        _authClient = authClient;
        _messageBoxService = messageBoxService;
        _windowService = windowService;

        LoginCommand = new DelegateCommand(async () => await ExecuteLoginAsync());
        RegisterCommand = new DelegateCommand(ExecuteRegister);
    }

    public event Action? RequestClose;

    public string Email
    {
        get => _email;
        set => SetProperty(ref _email, value);
    }

    public string Password
    {
        get => _password;
        set => SetProperty(ref _password, value);
    }

    public bool IsBusy
    {
        get => _isBusy;
        set => SetProperty(ref _isBusy, value);
    }

    public DelegateCommand LoginCommand { get; }

    public DelegateCommand RegisterCommand { get; }

    private async Task ExecuteLoginAsync()
    {
        if (IsBusy)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(Email))
        {
            _messageBoxService.ShowError("Enter email.", "Login");
            return;
        }

        if (string.IsNullOrWhiteSpace(Password))
        {
            _messageBoxService.ShowError("Enter password.", "Login");
            return;
        }

        try
        {
            IsBusy = true;

            await _authClient.LoginAsync(Email.Trim(), Password);

            _windowService.OpenMainWindow();
            RequestClose?.Invoke();
        }
        catch (Exception ex)
        {
            _messageBoxService.ShowError(ex.Message, "Login");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void ExecuteRegister()
    {
        _windowService.OpenRegisterWindow();
    }
}