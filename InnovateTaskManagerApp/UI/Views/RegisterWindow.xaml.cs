using System.Windows;
using System.Windows.Controls;
using Client.UI.ViewModels;

namespace Client.UI.Views;

public partial class RegisterWindow : Window
{
    public RegisterWindow(RegisterWindowViewModel viewModel)
    {
        InitializeComponent();

        DataContext = viewModel;
        viewModel.RequestClose += () => Close();
    }

    private void PasswordBox_OnPasswordChanged(object sender, RoutedEventArgs e)
    {
        if (DataContext is RegisterWindowViewModel viewModel && sender is PasswordBox passwordBox)
        {
            viewModel.Password = passwordBox.Password;
        }
    }

    private void ConfirmPasswordBox_OnPasswordChanged(object sender, RoutedEventArgs e)
    {
        if (DataContext is RegisterWindowViewModel viewModel && sender is PasswordBox passwordBox)
        {
            viewModel.ConfirmPassword = passwordBox.Password;
        }
    }
}