using System.Linq;
using InnovateTaskManagerApp.Application.Interfaces;
using Prism.Ioc;
using WpfApplication = global::System.Windows.Application;
using WpfWindow = global::System.Windows.Window;

namespace InnovateTaskManagerApp.Application.Services
{
    public class WindowService : IWindowService
    {
        private readonly IContainerProvider _container;

        public WindowService(IContainerProvider container)
        {
            _container = container;
        }

        public TWindow Show<TWindow>() where TWindow : WpfWindow
        {
            TWindow window = _container.Resolve<TWindow>();
            window.Show();
            return window;
        }

        public void Close<TWindow>() where TWindow : WpfWindow
        {
            WpfWindow? window = WpfApplication.Current?.Windows
                .OfType<WpfWindow>()
                .FirstOrDefault(x => x is TWindow);

            window?.Close();
        }
    }
}