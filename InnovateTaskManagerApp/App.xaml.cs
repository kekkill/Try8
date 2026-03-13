using System;
using System.Net.Http;
using System.Windows;
using Client.Application.Interfaces;
using Client.Application.Services;
using Client.Application.Session;
using InnovateTaskManagerApp.Application.Interfaces;
using InnovateTaskManagerApp.Application.Services;
using InnovateTaskManagerApp.UI.Views;
using Prism.DryIoc;
using Prism.Ioc;

namespace InnovateTaskManagerApp
{
    public partial class App : PrismApplication
    {
        protected override Window CreateShell()
        {
            return Container.Resolve<LoginWindow>();
        }

        protected override void RegisterTypes(IContainerRegistry containerRegistry)
        {
            containerRegistry.RegisterSingleton<AuthSession>();
            containerRegistry.RegisterSingleton<HttpClient>(CreateHttpClient);

            containerRegistry.Register<IAuthClient, AuthClient>();
            containerRegistry.Register<ITasksClient, TasksClient>();
            containerRegistry.Register<IPrioritiesClient, PrioritiesClient>();
            containerRegistry.Register<IProcessesClient, ProcessesClient>();

            containerRegistry.Register<LoginWindow>();
            containerRegistry.Register<RegisterWindow>();
            containerRegistry.Register<MainWindow>();

            containerRegistry.Register<SystemClient>();
        }

        private HttpClient CreateHttpClient()
        {
            HttpClient client = new HttpClient();
            client.BaseAddress = new Uri("https://localhost:7263");
            return client;
        }
    }
}