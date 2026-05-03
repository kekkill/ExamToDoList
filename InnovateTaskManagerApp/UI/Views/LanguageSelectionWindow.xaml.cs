using System.Windows;
using Client.UI.ViewModels;

namespace Client.UI.Views;

public partial class LanguageSelectionWindow : Window
{
    public LanguageSelectionWindow(LanguageSelectionWindowViewModel viewModel)
    {
        InitializeComponent();

        DataContext = viewModel;
        viewModel.RequestClose += () => Close();
    }
}