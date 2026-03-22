using System.Windows;

namespace InnovateTaskManagerApp.Application.Interfaces
{
    public interface IWindowService
    {
        TWindow Show<TWindow>() where TWindow : Window;
        void Close<TWindow>() where TWindow : Window;
    }
}