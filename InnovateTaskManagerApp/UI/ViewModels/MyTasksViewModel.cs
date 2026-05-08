using System.Collections.ObjectModel;
using Client.Application.Interfaces;
using Client.Application.Models;
using Client.Resources;
using Client.UI.Views;
using Prism.Commands;
using Prism.Mvvm;

namespace Client.UI.ViewModels;

public sealed class MyTasksViewModel : BindableBase
{
    private readonly ITasksClient _tasksClient;
    private readonly IEmployeesClient _employeesClient;
    private readonly IMessageBoxService _messageBoxService;
    private readonly ISessionService _sessionService;
    private TaskListItemModel? _selectedTask;
    private string _searchText = string.Empty;
    private int _selectedSearchStatus;
    private int _selectedSearchPriority;
    private bool _isBusy;

    public MyTasksViewModel(
        ITasksClient tasksClient,
        IEmployeesClient employeesClient,
        IMessageBoxService messageBoxService,
        ISessionService sessionService)
    {
        _tasksClient = tasksClient;
        _employeesClient = employeesClient;
        _messageBoxService = messageBoxService;
        _sessionService = sessionService;

        SearchCommand = new DelegateCommand(async () => await SearchAsync());
        EditTaskCommand = new DelegateCommand<object>(async value => await EditTaskAsync(value as TaskListItemModel));
        ShowInfoCommand = new DelegateCommand<object>(async value => await ShowInfoAsync(value as TaskListItemModel));

        SearchStatusOptions.Add(new LookupItemModel { Id = 0, Name = Strings.Common_AllStatuses });
        foreach (var status in TaskLists.Statuses)
        {
            SearchStatusOptions.Add(status);
        }

        SearchPriorityOptions.Add(new LookupItemModel { Id = 0, Name = Strings.Common_AllPriorities });
        foreach (var priority in TaskLists.Priorities)
        {
            SearchPriorityOptions.Add(priority);
        }
    }

    public ObservableCollection<TaskListItemModel> Tasks { get; } = new();

    public ObservableCollection<LookupItemModel> SearchStatusOptions { get; } = new();

    public ObservableCollection<LookupItemModel> SearchPriorityOptions { get; } = new();

    public DelegateCommand SearchCommand { get; }

    public DelegateCommand<object> EditTaskCommand { get; }

    public DelegateCommand<object> ShowInfoCommand { get; }

    public bool IsBusy
    {
        get => _isBusy;
        set => SetProperty(ref _isBusy, value);
    }

    public string SearchText
    {
        get => _searchText;
        set => SetProperty(ref _searchText, value);
    }

    public int SelectedSearchStatus
    {
        get => _selectedSearchStatus;
        set => SetProperty(ref _selectedSearchStatus, value);
    }

    public int SelectedSearchPriority
    {
        get => _selectedSearchPriority;
        set => SetProperty(ref _selectedSearchPriority, value);
    }

    public TaskListItemModel? SelectedTask
    {
        get => _selectedTask;
        set => SetProperty(ref _selectedTask, value);
    }

    public Task InitializeAsync()
    {
        return SearchAsync();
    }

    private async Task SearchAsync()
    {
        if (IsBusy)
        {
            return;
        }

        if (!_sessionService.EmployeeId.HasValue)
        {
            _messageBoxService.ShowError(
                Strings.Error_WorkerNotLinked,
                Strings.MessageBox_MyTasks);
            return;
        }

        try
        {
            IsBusy = true;

            var result = await _tasksClient.SearchAsync(new TaskSearchModel
            {
                Search = SearchText,
                EmployeeId = _sessionService.EmployeeId.Value,
                Status = SelectedSearchStatus > 0 ? SelectedSearchStatus : null,
                Priority = SelectedSearchPriority > 0 ? SelectedSearchPriority : null,
                Page = 1,
                PageSize = 100
            });

            Tasks.Clear();

            foreach (var item in result.Items)
            {
                Tasks.Add(item);
            }
        }
        catch (Exception ex)
        {
            _messageBoxService.ShowError(ex.Message, Strings.MessageBox_MyTasks);
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task EditTaskAsync(TaskListItemModel? task)
    {
        if (task is null)
        {
            _messageBoxService.ShowError(
                Strings.Validation_SelectTaskFirst,
                Strings.MessageBox_MyTasks);
            return;
        }

        if (!_sessionService.EmployeeId.HasValue)
        {
            _messageBoxService.ShowError(
                Strings.Error_WorkerNotLinked,
                Strings.MessageBox_MyTasks);
            return;
        }

        try
        {
            IsBusy = true;

            var details = await _tasksClient.GetByIdAsync(task.Id);

            if (details.EmployeeId != _sessionService.EmployeeId.Value)
            {
                _messageBoxService.ShowError(
                    Strings.Error_EditOwnTasksOnly,
                    Strings.MessageBox_MyTasks);
                return;
            }

            var employee = await TryGetEmployeeAsync(details.EmployeeId);

            IsBusy = false;

            var selectedEmployee = new EmployeeLookupModel
            {
                Id = details.EmployeeId,
                Name = employee?.Name ?? details.EmployeeName,
                AvatarUrl = employee?.AvatarUrl,
                AvatarBytes = employee?.AvatarBytes
            };

            var editorViewModel = new TaskEditorViewModel(
                _employeesClient,
                _messageBoxService,
                new SaveTaskModel
                {
                    Title = details.Title,
                    Description = details.Description,
                    DueDate = details.DueDate,
                    Status = details.Status,
                    Priority = details.Priority,
                    EmployeeId = details.EmployeeId
                },
                selectedEmployee,
                Strings.TaskEditor_EditMyTaskTitle,
                canChangeEmployee: false);

            var window = new TaskEditorWindow(editorViewModel)
            {
                Owner = global::System.Windows.Application.Current.MainWindow
            };

            LocalizationManager.ApplyToWindow(window);

            if (window.ShowDialog() != true)
            {
                return;
            }

            var model = editorViewModel.BuildModel();
            model.EmployeeId = _sessionService.EmployeeId.Value;

            IsBusy = true;
            await _tasksClient.UpdateAsync(details.Id, model);
            IsBusy = false;

            await SearchAsync();

            _messageBoxService.ShowInfo(
                Strings.Info_TaskSaved,
                Strings.MessageBox_MyTasks);
        }
        catch (Exception ex)
        {
            _messageBoxService.ShowError(ex.Message, Strings.MessageBox_MyTasks);
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task ShowInfoAsync(TaskListItemModel? task)
    {
        if (task is null)
        {
            return;
        }

        if (!_sessionService.EmployeeId.HasValue)
        {
            _messageBoxService.ShowError(
                Strings.Error_WorkerNotLinked,
                Strings.MessageBox_MyTasks);
            return;
        }

        try
        {
            IsBusy = true;

            var details = await _tasksClient.GetByIdAsync(task.Id);

            if (details.EmployeeId != _sessionService.EmployeeId.Value)
            {
                _messageBoxService.ShowError(
                    Strings.Error_ViewOwnTasksOnly,
                    Strings.MessageBox_MyTasks);
                return;
            }

            var employee = await TryGetEmployeeAsync(details.EmployeeId);

            IsBusy = false;

            var window = new TaskInfoWindow(new TaskInfoViewModel(details, employee))
            {
                Owner = global::System.Windows.Application.Current.MainWindow
            };

            LocalizationManager.ApplyToWindow(window);
            window.ShowDialog();
        }
        catch (Exception ex)
        {
            _messageBoxService.ShowError(ex.Message, Strings.MessageBox_TaskInformation);
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task<EmployeeDetailsModel?> TryGetEmployeeAsync(int employeeId)
    {
        try
        {
            return await _employeesClient.GetByIdAsync(employeeId);
        }
        catch
        {
            return null;
        }
    }
}
