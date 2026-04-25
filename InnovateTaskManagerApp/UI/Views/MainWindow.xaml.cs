using System.Windows;
using Client.UI.ViewModels;

namespace Client.UI.Views;

public partial class MainWindow : Window
{
    private readonly MainWindowViewModel _viewModel;

    public MainWindow(MainWindowViewModel viewModel)
    {
        InitializeComponent();

        _viewModel = viewModel;
        DataContext = viewModel;

        Loaded += MainWindow_Loaded;
        viewModel.RequestClose += () => Close();
    }

    private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        Loaded -= MainWindow_Loaded;

        ApplyRoleVisibility();

        await _viewModel.InitializeAsync();
    }

    private void ApplyRoleVisibility()
    {
        if (_viewModel.IsWorker)
        {
            AdminTasksTab.Visibility = Visibility.Collapsed;
            EmployeesTab.Visibility = Visibility.Collapsed;
            WorkerTasksTab.Visibility = Visibility.Visible;
            MainTabs.SelectedItem = WorkerTasksTab;
            return;
        }

        AdminTasksTab.Visibility = Visibility.Visible;
        EmployeesTab.Visibility = Visibility.Visible;
        WorkerTasksTab.Visibility = Visibility.Collapsed;
        MainTabs.SelectedItem = AdminTasksTab;
    }
}