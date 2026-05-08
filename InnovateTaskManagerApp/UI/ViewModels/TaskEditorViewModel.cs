using System.Collections.ObjectModel;
using Client.Application.Interfaces;
using Client.Application.Models;
using Client.Resources;
using Prism.Commands;
using Prism.Mvvm;

namespace Client.UI.ViewModels;

public sealed class TaskEditorViewModel : BindableBase
{
    private readonly IEmployeesClient _employeesClient;
    private readonly IMessageBoxService _messageBoxService;
    private string _title = string.Empty;
    private string _description = string.Empty;
    private DateTime? _dueDate = DateTime.Today;
    private int _status = 1;
    private int _priority = 2;
    private EmployeeLookupModel? _selectedEmployee;
    private string _employeeSearchText = string.Empty;
    private EmployeeListItemModel? _selectedEmployeeResult;
    private bool _isBusy;

    public TaskEditorViewModel(
        IEmployeesClient employeesClient,
        IMessageBoxService messageBoxService,
        SaveTaskModel task,
        EmployeeLookupModel? employee,
        string windowTitle,
        bool canChangeEmployee = true)
    {
        _employeesClient = employeesClient;
        _messageBoxService = messageBoxService;

        WindowTitle = windowTitle;
        CanChangeEmployee = canChangeEmployee;
        Title = task.Title;
        Description = task.Description ?? string.Empty;
        DueDate = task.DueDate ?? DateTime.Today;
        Status = task.Status == 0 ? 1 : task.Status;
        Priority = task.Priority == 0 ? 2 : task.Priority;
        SelectedEmployee = employee;
        EmployeeSearchText = employee?.Name ?? string.Empty;

        foreach (var status in TaskLists.Statuses)
        {
            StatusOptions.Add(status);
        }

        foreach (var priority in TaskLists.Priorities)
        {
            PriorityOptions.Add(priority);
        }

        SearchEmployeesCommand = new DelegateCommand(async () => await SearchEmployeesAsync());
        ChooseEmployeeCommand = new DelegateCommand(ChooseSelectedEmployee);
    }

    public string WindowTitle { get; }

    public bool CanChangeEmployee { get; }

    public ObservableCollection<LookupItemModel> StatusOptions { get; } = new();

    public ObservableCollection<LookupItemModel> PriorityOptions { get; } = new();

    public ObservableCollection<EmployeeListItemModel> EmployeeResults { get; } = new();

    public DelegateCommand SearchEmployeesCommand { get; }

    public DelegateCommand ChooseEmployeeCommand { get; }

    public bool IsBusy
    {
        get => _isBusy;
        set => SetProperty(ref _isBusy, value);
    }

    public string Title
    {
        get => _title;
        set => SetProperty(ref _title, value);
    }

    public string Description
    {
        get => _description;
        set => SetProperty(ref _description, value);
    }

    public DateTime? DueDate
    {
        get => _dueDate;
        set => SetProperty(ref _dueDate, value);
    }

    public int Status
    {
        get => _status;
        set => SetProperty(ref _status, value);
    }

    public int Priority
    {
        get => _priority;
        set => SetProperty(ref _priority, value);
    }

    public EmployeeLookupModel? SelectedEmployee
    {
        get => _selectedEmployee;
        set
        {
            if (SetProperty(ref _selectedEmployee, value))
            {
                RaisePropertyChanged(nameof(SelectedEmployeeName));
                RaisePropertyChanged(nameof(SelectedEmployeeAvatarSource));
            }
        }
    }

    public string SelectedEmployeeName =>
        SelectedEmployee?.Name ?? Strings.Common_EmployeeNotSelected;

    public object? SelectedEmployeeAvatarSource =>
        SelectedEmployee?.AvatarBytes is { Length: > 0 } avatarBytes
            ? avatarBytes
            : SelectedEmployee?.AvatarUrl;

    public string EmployeeSearchText
    {
        get => _employeeSearchText;
        set => SetProperty(ref _employeeSearchText, value);
    }

    public EmployeeListItemModel? SelectedEmployeeResult
    {
        get => _selectedEmployeeResult;
        set => SetProperty(ref _selectedEmployeeResult, value);
    }

    public async Task InitializeAsync()
    {
        if (CanChangeEmployee)
        {
            await SearchEmployeesAsync();
        }
    }

    public async Task SearchEmployeesAsync()
    {
        if (!CanChangeEmployee || IsBusy)
        {
            return;
        }

        try
        {
            IsBusy = true;

            var result = await _employeesClient.SearchAsync(new EmployeeSearchModel
            {
                Search = EmployeeSearchText,
                Page = 1,
                PageSize = 50
            });

            EmployeeResults.Clear();

            foreach (var employee in result.Items)
            {
                EmployeeResults.Add(employee);
            }

            SelectedEmployeeResult = EmployeeResults.FirstOrDefault(x => x.Id == SelectedEmployee?.Id)
                ?? EmployeeResults.FirstOrDefault();
        }
        catch (Exception ex)
        {
            _messageBoxService.ShowError(ex.Message, Strings.MessageBox_Employees);
        }
        finally
        {
            IsBusy = false;
        }
    }

    public void ChooseSelectedEmployee()
    {
        if (!CanChangeEmployee)
        {
            return;
        }

        if (SelectedEmployeeResult is null)
        {
            _messageBoxService.ShowError(
                Strings.Validation_SelectEmployeeFirst,
                Strings.MessageBox_Employees);
            return;
        }

        SelectedEmployee = new EmployeeLookupModel
        {
            Id = SelectedEmployeeResult.Id,
            Name = SelectedEmployeeResult.Name,
            AvatarUrl = SelectedEmployeeResult.AvatarUrl,
            AvatarBytes = SelectedEmployeeResult.AvatarBytes
        };
    }

    public bool Validate(out string message)
    {
        if (string.IsNullOrWhiteSpace(Title))
        {
            message = Strings.Validation_TaskTitleRequired;
            return false;
        }

        if (SelectedEmployee is null)
        {
            message = Strings.Validation_SelectEmployeeForTask;
            return false;
        }

        if (Status <= 0)
        {
            message = Strings.Validation_SelectTaskStatus;
            return false;
        }

        if (Priority <= 0)
        {
            message = Strings.Validation_SelectTaskPriority;
            return false;
        }

        message = string.Empty;
        return true;
    }

    public SaveTaskModel BuildModel()
    {
        return new SaveTaskModel
        {
            Title = Title.Trim(),
            Description = string.IsNullOrWhiteSpace(Description) ? null : Description.Trim(),
            DueDate = DueDate?.Date,
            Status = Status,
            Priority = Priority,
            EmployeeId = SelectedEmployee!.Id
        };
    }
}
