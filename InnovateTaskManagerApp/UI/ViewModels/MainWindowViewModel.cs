using Client.Application.Interfaces;
using Prism.Commands;
using Prism.Mvvm;

namespace Client.UI.ViewModels;

public sealed class MainWindowViewModel : BindableBase
{
    private readonly ISessionService _sessionService;
    private readonly IWindowService _windowService;

    public MainWindowViewModel(
        ISessionService sessionService,
        IWindowService windowService,
        EmployeesViewModel employees,
        TasksViewModel tasks,
        MyTasksViewModel myTasks)
    {
        _sessionService = sessionService;
        _windowService = windowService;

        Employees = employees;
        Tasks = tasks;
        MyTasks = myTasks;

        LogoutCommand = new DelegateCommand(ExecuteLogout);
    }

    public event Action? RequestClose;

    public EmployeesViewModel Employees { get; }

    public TasksViewModel Tasks { get; }

    public MyTasksViewModel MyTasks { get; }

    public string CurrentUserEmail =>
        _sessionService.Email ?? string.Empty;

    public bool IsWorker =>
        string.Equals(_sessionService.Role, "Worker", StringComparison.OrdinalIgnoreCase);

    public bool IsAdmin =>
        !IsWorker;

    public DelegateCommand LogoutCommand { get; }

    public async Task InitializeAsync()
    {
        if (IsWorker)
        {
            await MyTasks.InitializeAsync();
        }
        else
        {
            await Employees.InitializeAsync();
            await Tasks.InitializeAsync();
        }

        RaisePropertyChanged(nameof(CurrentUserEmail));
        RaisePropertyChanged(nameof(IsWorker));
        RaisePropertyChanged(nameof(IsAdmin));
    }

    private void ExecuteLogout()
    {
        _sessionService.Clear();
        _windowService.OpenLoginWindow();
        RequestClose?.Invoke();
    }
}