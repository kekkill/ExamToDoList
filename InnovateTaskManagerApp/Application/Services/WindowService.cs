using Client.Application.Interfaces;
using Client.UI.Views;
using Prism.Ioc;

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
        window.Show();
    }

    public void OpenMainWindow()
    {
        var window = _containerProvider.Resolve<MainWindow>();
        window.Show();
    }

    public void OpenRegisterWindow()
    {
        var window = _containerProvider.Resolve<RegisterWindow>();

        if (global::System.Windows.Application.Current.MainWindow is not null)
        {
            window.Owner = global::System.Windows.Application.Current.MainWindow;
        }

        window.ShowDialog();
    }
}