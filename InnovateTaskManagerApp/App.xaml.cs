using Client.Application.Interfaces;
using Client.Application.Services;
using Client.UI.ViewModels;
using Client.UI.Views;
using Microsoft.Extensions.Configuration;
using Prism.DryIoc;
using Prism.Ioc;
using System.Net.Http;
using System.Windows;

namespace Client;

public partial class App : PrismApplication
{
    private readonly IConfiguration _configuration;

    public App()
    {
        _configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
            .Build();
    }

    protected override void OnStartup(StartupEventArgs e)
    {
        ShutdownMode = ShutdownMode.OnLastWindowClose;
        base.OnStartup(e);
    }

    protected override Window CreateShell()
    {
        return Container.Resolve<LoginWindow>();
    }

    protected override void RegisterTypes(IContainerRegistry containerRegistry)
    {
        containerRegistry.RegisterInstance(CreateHttpClient());

        containerRegistry.RegisterSingleton<ISessionService, SessionService>();
        containerRegistry.RegisterSingleton<IWindowService, WindowService>();
        containerRegistry.RegisterSingleton<IAuthClient, AuthClient>();
        containerRegistry.RegisterSingleton<IEmployeesClient, EmployeesClient>();
        containerRegistry.RegisterSingleton<ITasksClient, TasksClient>();
        containerRegistry.RegisterSingleton<IMessageBoxService, MessageBoxService>();
        containerRegistry.RegisterSingleton<IFileDialogService, FileDialogService>();

        containerRegistry.Register<LoginWindow>();
        containerRegistry.Register<RegisterWindow>();
        containerRegistry.Register<MainWindow>();

        containerRegistry.Register<LoginWindowViewModel>();
        containerRegistry.Register<RegisterWindowViewModel>();
        containerRegistry.Register<MainWindowViewModel>();
        containerRegistry.Register<EmployeesViewModel>();
        containerRegistry.Register<TasksViewModel>();
        containerRegistry.Register<MyTasksViewModel>();
    }

    private HttpClient CreateHttpClient()
    {
        string baseUrl = _configuration["Api:BaseUrl"]
            ?? throw new InvalidOperationException("Api:BaseUrl is not configured.");

        return new HttpClient
        {
            BaseAddress = new Uri(baseUrl, UriKind.Absolute),
            Timeout = TimeSpan.FromSeconds(30)
        };
    }
}