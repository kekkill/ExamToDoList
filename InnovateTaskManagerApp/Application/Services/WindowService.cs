using System.Windows;
using Client.Application.Interfaces;
using Client.Resources;
using Client.UI.Views;
using Prism.Ioc;
using WpfApplication = System.Windows.Application;

namespace Client.Application.Services;

public sealed class WindowService : IWindowService
{
    private readonly IContainerProvider _containerProvider;

    public WindowService(IContainerProvider containerProvider)
    {
        _containerProvider = containerProvider;
    }

    public void OpenLoginWindow()
    {
        var window = _containerProvider.Resolve<LoginWindow>();
        ShowAsMainWindow(window);
    }

    public void OpenMainWindow()
    {
        var window = _containerProvider.Resolve<MainWindow>();
        ShowAsMainWindow(window);
    }

    public void OpenRegisterWindow()
    {
        var window = _containerProvider.Resolve<RegisterWindow>();

        if (WpfApplication.Current.MainWindow is not null)
        {
            window.Owner = WpfApplication.Current.MainWindow;
        }

        LocalizationManager.ApplyToWindow(window);
        window.ShowDialog();
    }

    private static void ShowAsMainWindow(Window window)
    {
        LocalizationManager.ApplyToWindow(window);

        WpfApplication.Current.MainWindow = window;
        window.Show();
    }
}