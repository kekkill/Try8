using System.Net.Http;
using System.Windows;
using InnovateTaskManagerApp.Application.Interfaces;
using InnovateTaskManagerApp.Application.Services;
using InnovateTaskManagerApp.Application.Session;
using InnovateTaskManagerApp.UI.ViewModels;
using InnovateTaskManagerApp.UI.Views;
using Prism.DryIoc;
using Prism.Ioc;

namespace InnovateTaskManagerApp
{
    public partial class App : PrismApplication
    {
        private const string ApiBaseUrl = "https://localhost:7263/";

        protected override Window CreateShell()
        {
            return Container.Resolve<LoginWindow>();
        }

        protected override void RegisterTypes(IContainerRegistry containerRegistry)
        {
            containerRegistry.RegisterSingleton<AuthSession>();
            containerRegistry.RegisterSingleton<HttpClient>(CreateHttpClient);
            containerRegistry.RegisterSingleton<IWindowService, WindowService>();

            containerRegistry.Register<IAuthClient, AuthClient>();
            containerRegistry.Register<ITasksClient, TasksClient>();
            containerRegistry.Register<IPrioritiesClient, PrioritiesClient>();
            containerRegistry.Register<IProcessesClient, ProcessesClient>();
            containerRegistry.Register<IUsersClient, UsersClient>();

            containerRegistry.Register<SystemClient>();

            containerRegistry.Register<LoginViewModel>();
            containerRegistry.Register<RegisterViewModel>();
            containerRegistry.Register<TasksViewModel>();
            containerRegistry.Register<ProcessesViewModel>();
            containerRegistry.Register<PrioritiesViewModel>();
            containerRegistry.Register<DebugViewModel>();

            containerRegistry.Register<LoginWindow>();
            containerRegistry.Register<RegisterWindow>();
            containerRegistry.Register<MainWindow>();
        }

        private HttpClient CreateHttpClient()
        {
            HttpClient client = new HttpClient();
            client.BaseAddress = new Uri(ApiBaseUrl, UriKind.Absolute);
            return client;
        }
    }
}