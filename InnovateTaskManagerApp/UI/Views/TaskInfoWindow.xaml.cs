using System.Windows;
using Client.UI.ViewModels;

namespace Client.UI.Views;

public partial class TaskInfoWindow : Window
{
    public TaskInfoWindow(TaskInfoViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }

    private void Close_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
