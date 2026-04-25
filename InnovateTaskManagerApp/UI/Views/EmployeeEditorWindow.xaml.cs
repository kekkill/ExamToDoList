using System.Windows;
using Client.UI.ViewModels;

namespace Client.UI.Views;

public partial class EmployeeEditorWindow : Window
{
    private readonly EmployeeEditorViewModel _viewModel;

    public EmployeeEditorWindow(EmployeeEditorViewModel viewModel)
    {
        InitializeComponent();

        _viewModel = viewModel;
        DataContext = viewModel;
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        if (!_viewModel.Validate(out var message))
        {
            MessageBox.Show(this, message, "Employee", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        DialogResult = true;
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
    }
}