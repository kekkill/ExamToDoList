using System.Collections.ObjectModel;
using Client.Application.Interfaces;
using Client.Application.Models;
using Client.Resources;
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
        EditEmployeeCommand = new DelegateCommand<object>(async value => await EditEmployeeAsync(value as EmployeeListItemModel));
        DeleteEmployeeCommand = new DelegateCommand<object>(async value => await DeleteEmployeeAsync(value as EmployeeListItemModel));
        CreateTaskForEmployeeCommand = new DelegateCommand<object>(async value => await CreateTaskForEmployeeAsync(value as EmployeeListItemModel));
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
            _messageBoxService.ShowError(ex.Message, Strings.MessageBox_Employees);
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

        LocalizationManager.ApplyToWindow(window);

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

            _messageBoxService.ShowInfo(
                Strings.Info_EmployeeCreated,
                Strings.MessageBox_Employees);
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

    private async Task EditEmployeeAsync(EmployeeListItemModel? employee)
    {
        if (employee is null)
        {
            _messageBoxService.ShowError(
                Strings.Validation_SelectEmployeeFirst,
                Strings.MessageBox_Employees);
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

            LocalizationManager.ApplyToWindow(window);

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

            _messageBoxService.ShowInfo(
                Strings.Info_EmployeeSaved,
                Strings.MessageBox_Employees);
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

    private async Task DeleteEmployeeAsync(EmployeeListItemModel? employee)
    {
        if (employee is null)
        {
            _messageBoxService.ShowError(
                Strings.Validation_SelectEmployeeFirst,
                Strings.MessageBox_Employees);
            return;
        }

        if (!_messageBoxService.Confirm(
                string.Format(Strings.Confirm_DeleteEmployeeFormat, employee.Name),
                Strings.MessageBox_Employees))
        {
            return;
        }

        try
        {
            IsBusy = true;
            await _employeesClient.DeleteAsync(employee.Id);
            IsBusy = false;

            await SearchAsync();

            _messageBoxService.ShowInfo(
                Strings.Info_EmployeeDeleted,
                Strings.MessageBox_Employees);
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

    private async Task CreateTaskForEmployeeAsync(EmployeeListItemModel? employee)
    {
        if (employee is null)
        {
            _messageBoxService.ShowError(
                Strings.Validation_SelectEmployeeFirst,
                Strings.MessageBox_Employees);
            return;
        }

        var selectedEmployee = new EmployeeLookupModel
        {
            Id = employee.Id,
            Name = employee.Name,
            AvatarUrl = employee.AvatarUrl,
            AvatarBytes = employee.AvatarBytes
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
            string.Format(Strings.TaskEditor_CreateForEmployeeTitleFormat, employee.Name),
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

        try
        {
            IsBusy = true;
            await _tasksClient.CreateAsync(editorViewModel.BuildModel());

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
}
