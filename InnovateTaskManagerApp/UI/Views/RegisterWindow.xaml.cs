using System.Windows;
using System.Windows.Controls;
using InnovateTaskManagerApp.UI.ViewModels;

namespace InnovateTaskManagerApp.UI.Views
{
    public partial class RegisterWindow : Window
    {
        private readonly RegisterViewModel _viewModel;

        public RegisterWindow(RegisterViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            DataContext = _viewModel;
        }

        private void PasswordBox_OnPasswordChanged(object sender, RoutedEventArgs e)
        {
            PasswordBox? box = sender as PasswordBox;
            if (box == null)
            {
                return;
            }

            _viewModel.Password = box.Password;
        }

        private void ConfirmPasswordBox_OnPasswordChanged(object sender, RoutedEventArgs e)
        {
            PasswordBox? box = sender as PasswordBox;
            if (box == null)
            {
                return;
            }

            _viewModel.ConfirmPassword = box.Password;
        }
    }
}