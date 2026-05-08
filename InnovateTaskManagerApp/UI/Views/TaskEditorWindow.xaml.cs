using System.Windows;
using System.Windows.Input;
using Client.UI.ViewModels;
using Client.Resources;

namespace Client.UI.Views;

public partial class TaskEditorWindow : Window
{
    private readonly TaskEditorViewModel _viewModel;

    public TaskEditorWindow(TaskEditorViewModel viewModel)
    {
        InitializeComponent();

        _viewModel = viewModel;
        DataContext = viewModel;

        Loaded += async (_, _) => await _viewModel.InitializeAsync();
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        if (!_viewModel.Validate(out var message))
        {
            MessageBox.Show(this, message, Strings.MessageBox_Task, MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        DialogResult = true;
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
    }

    private void EmployeeResultsGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (_viewModel.CanChangeEmployee)
        {
            _viewModel.ChooseSelectedEmployee();
        }
    }
}
