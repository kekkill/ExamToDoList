using System.Collections.ObjectModel;
using Client.Application.Interfaces;
using Client.Application.Models;
using Client.UI.Views;
using Prism.Commands;
using Prism.Mvvm;

namespace Client.UI.ViewModels;

public sealed class EmployeesViewModel : BindableBase
{
    private readonly IEmployeesClient _employeesClient;
    private readonly ITasksClient _tasksClient;
    private readonly IMessageBoxService _messageBoxService;
    private readonly IFileDialogService _fileDialogService;

    private EmployeeListItemModel? _selectedEmployee;
    private string _searchText = string.Empty;
    private bool _isBusy;

    public EmployeesViewModel(
        IEmployeesClient employeesClient,
        ITasksClient tasksClient,
        IMessageBoxService messageBoxService,
        IFileDialogService fileDialogService)
    {
        _employeesClient = employeesClient;
        _tasksClient = tasksClient;
        _messageBoxService = messageBoxService;
        _fileDialogService = fileDialogService;

        SearchCommand = new DelegateCommand(async () => await SearchAsync());
        NewCommand = new DelegateCommand(async () => await CreateEmployeeAsync());

        EditEmployeeCommand = new DelegateCommand<object>(async value =>
            await EditEmployeeAsync(value as EmployeeListItemModel));

        DeleteEmployeeCommand = new DelegateCommand<object>(async value =>
            await DeleteEmployeeAsync(value as EmployeeListItemModel));

        CreateTaskForEmployeeCommand = new DelegateCommand<object>(async value =>
            await CreateTaskForEmployeeAsync(value as EmployeeListItemModel));
    }

    public ObservableCollection<EmployeeListItemModel> Employees { get; } = new();

    public DelegateCommand SearchCommand { get; }

    public DelegateCommand NewCommand { get; }

    public DelegateCommand<object> EditEmployeeCommand { get; }

    public DelegateCommand<object> DeleteEmployeeCommand { get; }

    public DelegateCommand<object> CreateTaskForEmployeeCommand { get; }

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

    public EmployeeListItemModel? SelectedEmployee
    {
        get => _selectedEmployee;
        set => SetProperty(ref _selectedEmployee, value);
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

        try
        {
            IsBusy = true;

            var result = await _employeesClient.SearchAsync(new EmployeeSearchModel
            {
                Search = SearchText,
                Page = 1,
                PageSize = 100
            });

            Employees.Clear();

            foreach (var item in result.Items)
            {
                Employees.Add(item);
            }
        }
        catch (Exception ex)
        {
            _messageBoxService.ShowError(ex.Message, "Employees");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task CreateEmployeeAsync()
    {
        var editorViewModel = new EmployeeEditorViewModel(_fileDialogService);
        var window = new EmployeeEditorWindow(editorViewModel)
        {
            Owner = global::System.Windows.Application.Current.MainWindow
        };

        if (window.ShowDialog() != true)
        {
            return;
        }

        try
        {
            IsBusy = true;

            var createdEmployee = await _employeesClient.CreateAsync(editorViewModel.BuildModel());

            if (!string.IsNullOrWhiteSpace(editorViewModel.SelectedAvatarPath))
            {
                await _employeesClient.UploadAvatarAsync(createdEmployee.Id, editorViewModel.SelectedAvatarPath);
            }

            IsBusy = false;
            await SearchAsync();

            _messageBoxService.ShowInfo("Employee created successfully.", "Employees");
        }
        catch (Exception ex)
        {
            _messageBoxService.ShowError(ex.Message, "Employees");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task EditEmployeeAsync(EmployeeListItemModel? employee)
    {
        if (employee is null)
        {
            _messageBoxService.ShowError("Select an employee first.", "Employees");
            return;
        }

        try
        {
            IsBusy = true;

            var details = await _employeesClient.GetByIdAsync(employee.Id);

            IsBusy = false;

            var editorViewModel = new EmployeeEditorViewModel(_fileDialogService, details);
            var window = new EmployeeEditorWindow(editorViewModel)
            {
                Owner = global::System.Windows.Application.Current.MainWindow
            };

            if (window.ShowDialog() != true)
            {
                return;
            }

            IsBusy = true;

            await _employeesClient.UpdateAsync(details.Id, editorViewModel.BuildModel());

            if (!string.IsNullOrWhiteSpace(editorViewModel.SelectedAvatarPath))
            {
                await _employeesClient.UploadAvatarAsync(details.Id, editorViewModel.SelectedAvatarPath);
            }

            IsBusy = false;
            await SearchAsync();

            _messageBoxService.ShowInfo("Employee saved successfully.", "Employees");
        }
        catch (Exception ex)
        {
            _messageBoxService.ShowError(ex.Message, "Employees");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task DeleteEmployeeAsync(EmployeeListItemModel? employee)
    {
        if (employee is null)
        {
            _messageBoxService.ShowError("Select an employee first.", "Employees");
            return;
        }

        if (!_messageBoxService.Confirm($"Delete employee '{employee.Name}'?", "Employees"))
        {
            return;
        }

        try
        {
            IsBusy = true;

            await _employeesClient.DeleteAsync(employee.Id);

            IsBusy = false;
            await SearchAsync();

            _messageBoxService.ShowInfo("Employee deleted successfully.", "Employees");
        }
        catch (Exception ex)
        {
            _messageBoxService.ShowError(ex.Message, "Employees");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task CreateTaskForEmployeeAsync(EmployeeListItemModel? employee)
    {
        if (employee is null)
        {
            _messageBoxService.ShowError("Select an employee first.", "Employees");
            return;
        }

        var selectedEmployee = new EmployeeLookupModel
        {
            Id = employee.Id,
            Name = employee.Name,
            AvatarUrl = employee.AvatarUrl
        };

        var editorViewModel = new TaskEditorViewModel(
            _employeesClient,
            _messageBoxService,
            new SaveTaskModel
            {
                DueDate = DateTime.Today,
                Status = 1,
                Priority = 2,
                EmployeeId = employee.Id
            },
            selectedEmployee,
            $"Create task for {employee.Name}",
            canChangeEmployee: false);

        var window = new TaskEditorWindow(editorViewModel)
        {
            Owner = global::System.Windows.Application.Current.MainWindow
        };

        if (window.ShowDialog() != true)
        {
            return;
        }

        try
        {
            IsBusy = true;

            await _tasksClient.CreateAsync(editorViewModel.BuildModel());

            _messageBoxService.ShowInfo("Task created.", "Tasks");
        }
        catch (Exception ex)
        {
            _messageBoxService.ShowError(ex.Message, "Tasks");
        }
        finally
        {
            IsBusy = false;
        }
    }
}