using InnovateTaskManagerApp.Application.Commands;
using InnovateTaskManagerApp.Application.Interfaces;
using InnovateTaskManagerApp.Application.Models;
using InnovateTaskManagerApp.UI.Views;
using Prism.Mvvm;

namespace InnovateTaskManagerApp.UI.ViewModels
{
    public class LoginViewModel : BindableBase
    {
        private readonly IAuthClient _authClient;
        private readonly IWindowService _windowService;

        private string _userName = string.Empty;
        private string _password = string.Empty;
        private string _errorText = string.Empty;
        private bool _isBusy;

        public LoginViewModel(IAuthClient authClient, IWindowService windowService)
        {
            _authClient = authClient;
            _windowService = windowService;

            LoginCommand = new AsyncDelegateCommand(ExecuteLoginAsync, CanExecuteCommands);
            OpenRegisterCommand = new AsyncDelegateCommand(ExecuteOpenRegisterAsync, CanExecuteCommands);
        }

        public string UserName
        {
            get { return _userName; }
            set { SetProperty(ref _userName, value); }
        }

        public string Password
        {
            get { return _password; }
            set { SetProperty(ref _password, value); }
        }

        public string ErrorText
        {
            get { return _errorText; }
            set { SetProperty(ref _errorText, value); }
        }

        public bool IsBusy
        {
            get { return _isBusy; }
            private set
            {
                if (SetProperty(ref _isBusy, value))
                {
                    RaiseCommands();
                }
            }
        }

        public AsyncDelegateCommand LoginCommand { get; }
        public AsyncDelegateCommand OpenRegisterCommand { get; }

        private bool CanExecuteCommands()
        {
            return !IsBusy;
        }

        private async Task ExecuteLoginAsync()
        {
            try
            {
                ErrorText = string.Empty;

                if (string.IsNullOrWhiteSpace(UserName))
                {
                    ErrorText = "UserName is required.";
                    return;
                }

                if (string.IsNullOrWhiteSpace(Password))
                {
                    ErrorText = "Password is required.";
                    return;
                }

                IsBusy = true;

                LoginRequest request = new LoginRequest
                {
                    UserName = UserName.Trim(),
                    Password = Password
                };

                await _authClient.Login(request);
                await _authClient.GetMe();

                _windowService.Show<MainWindow>();
                _windowService.Close<LoginWindow>();
            }
            catch (Exception ex)
            {
                ErrorText = ex.Message;
            }
            finally
            {
                IsBusy = false;
            }
        }

        private Task ExecuteOpenRegisterAsync()
        {
            _windowService.Show<RegisterWindow>();
            _windowService.Close<LoginWindow>();
            return Task.CompletedTask;
        }

        private void RaiseCommands()
        {
            LoginCommand.RaiseCanExecuteChanged();
            OpenRegisterCommand.RaiseCanExecuteChanged();
        }
    }
}