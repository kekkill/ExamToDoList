using System.Collections.ObjectModel;
using Client.Application.Interfaces;
using Client.Application.Models;
using Client.Resources;
using Client.UI.Views;
using Prism.Commands;
using Prism.Mvvm;

namespace Client.UI.ViewModels;

public sealed class TasksViewModel : BindableBase
{
    private readonly ITasksClient _tasksClient;
    private readonly IEmployeesClient _employeesClient;
    private readonly IMessageBoxService _messageBoxService;
    private TaskListItemModel? _selectedTask;
    private string _searchText = string.Empty;
    private EmployeeLookupModel? _selectedSearchEmployee;
    private int _selectedSearchStatus;
    private int _selectedSearchPriority;
    private bool _isBusy;

    public TasksViewModel(
        ITasksClient tasksClient,
        IEmployeesClient employeesClient,
        IMessageBoxService messageBoxService)
    {
        _tasksClient = tasksClient;
        _employeesClient = employeesClient;
        _messageBoxService = messageBoxService;

        SearchCommand = new DelegateCommand(async () => await SearchAsync());
        AddTaskCommand = new DelegateCommand(async () => await AddTaskAsync());
        EditTaskCommand = new DelegateCommand<object>(async value => await EditTaskAsync(value as TaskListItemModel));
        DeleteTaskCommand = new DelegateCommand<object>(async value => await DeleteTaskAsync(value as TaskListItemModel));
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

    public ObservableCollection<EmployeeLookupModel> SearchEmployeeOptions { get; } = new();

    public ObservableCollection<LookupItemModel> SearchStatusOptions { get; } = new();

    public ObservableCollection<LookupItemModel> SearchPriorityOptions { get; } = new();

    public DelegateCommand SearchCommand { get; }

    public DelegateCommand AddTaskCommand { get; }

    public DelegateCommand<object> EditTaskCommand { get; }

    public DelegateCommand<object> DeleteTaskCommand { get; }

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

    public EmployeeLookupModel? SelectedSearchEmployee
    {
        get => _selectedSearchEmployee;
        set => SetProperty(ref _selectedSearchEmployee, value);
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

    public async Task InitializeAsync()
    {
        await LoadEmployeesAsync();
        await SearchAsync();
    }

    private async Task LoadEmployeesAsync()
    {
        var employees = await _employeesClient.GetLookupAsync();

        SearchEmployeeOptions.Clear();
        SearchEmployeeOptions.Add(new EmployeeLookupModel { Id = 0, Name = Strings.Common_AllEmployees });

        foreach (var employee in employees)
        {
            SearchEmployeeOptions.Add(employee);
        }

        SelectedSearchEmployee = SearchEmployeeOptions.FirstOrDefault();
    }

    private async Task SearchAsync()
    {
        if (IsBusy)
        {
            return;
        }

        try
        {
            IsBusy = true;

            var result = await _tasksClient.SearchAsync(new TaskSearchModel
            {
                Search = SearchText,
                EmployeeId = SelectedSearchEmployee is { Id: > 0 } ? SelectedSearchEmployee.Id : null,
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
            _messageBoxService.ShowError(ex.Message, Strings.MessageBox_Tasks);
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task AddTaskAsync()
    {
        var selectedEmployee = SelectedSearchEmployee is { Id: > 0 }
            ? SelectedSearchEmployee
            : null;

        var editorViewModel = new TaskEditorViewModel(
            _employeesClient,
            _messageBoxService,
            new SaveTaskModel
            {
                DueDate = DateTime.Today,
                Status = 1,
                Priority = 2,
                EmployeeId = selectedEmployee?.Id ?? 0
            },
            selectedEmployee,
            Strings.TaskEditor_CreateTitle);

        var window = new TaskEditorWindow(editorViewModel)
        {
            Owner = global::System.Windows.Application.Current.MainWindow
        };

        LocalizationManager.ApplyToWindow(window);

        if (window.ShowDialog() != true)
        {
            return;
        }

        try
        {
            IsBusy = true;
            await _tasksClient.CreateAsync(editorViewModel.BuildModel());
            IsBusy = false;

            await SearchAsync();

            _messageBoxService.ShowInfo(
                Strings.Info_TaskCreated,
                Strings.MessageBox_Tasks);
        }
        catch (Exception ex)
        {
            _messageBoxService.ShowError(ex.Message, Strings.MessageBox_Tasks);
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
                Strings.MessageBox_Tasks);
            return;
        }

        try
        {
            IsBusy = true;

            var details = await _tasksClient.GetByIdAsync(task.Id);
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
                Strings.TaskEditor_EditTitle);

            var window = new TaskEditorWindow(editorViewModel)
            {
                Owner = global::System.Windows.Application.Current.MainWindow
            };

            LocalizationManager.ApplyToWindow(window);

            if (window.ShowDialog() != true)
            {
                return;
            }

            IsBusy = true;
            await _tasksClient.UpdateAsync(details.Id, editorViewModel.BuildModel());
            IsBusy = false;

            await SearchAsync();

            _messageBoxService.ShowInfo(
                Strings.Info_TaskSaved,
                Strings.MessageBox_Tasks);
        }
        catch (Exception ex)
        {
            _messageBoxService.ShowError(ex.Message, Strings.MessageBox_Tasks);
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task DeleteTaskAsync(TaskListItemModel? task)
    {
        if (task is null)
        {
            _messageBoxService.ShowError(
                Strings.Validation_SelectTaskFirst,
                Strings.MessageBox_Tasks);
            return;
        }

        if (!_messageBoxService.Confirm(
                string.Format(Strings.Confirm_DeleteTaskFormat, task.Title),
                Strings.MessageBox_Tasks))
        {
            return;
        }

        try
        {
            IsBusy = true;
            await _tasksClient.DeleteAsync(task.Id);
            IsBusy = false;

            await SearchAsync();

            _messageBoxService.ShowInfo(
                Strings.Info_TaskDeleted,
                Strings.MessageBox_Tasks);
        }
        catch (Exception ex)
        {
            _messageBoxService.ShowError(ex.Message, Strings.MessageBox_Tasks);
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

        try
        {
            IsBusy = true;

            var details = await _tasksClient.GetByIdAsync(task.Id);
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
