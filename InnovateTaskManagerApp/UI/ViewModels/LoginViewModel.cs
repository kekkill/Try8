using InnovateTaskManagerApp.Application.Interfaces;
using InnovateTaskManagerApp.Application.Models;
using InnovateTaskManagerApp.UI.Views;
using Prism.Commands;
using Prism.Ioc;
using Prism.Mvvm;

namespace InnovateTaskManagerApp.UI.ViewModels
{
    public class LoginViewModel : BindableBase
    {
        private readonly IAuthClient _authClient;
        private readonly IContainerProvider _container;

        private string _userName;
        private string _password;
        private string _errorText;

        public LoginViewModel(IAuthClient authClient, IContainerProvider container)
        {
            _authClient = authClient;
            _container = container;

            _userName = string.Empty;
            _password = string.Empty;
            _errorText = string.Empty;

            LoginCommand = new DelegateCommand(ExecuteLogin);
            OpenRegisterCommand = new DelegateCommand(ExecuteOpenRegister);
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

        public DelegateCommand LoginCommand { get; private set; }
        public DelegateCommand OpenRegisterCommand { get; private set; }

        private async void ExecuteLogin()
        {
            try
            {
                ErrorText = string.Empty;

                LoginRequest request = new LoginRequest();
                request.UserName = UserName;
                request.Password = Password;

                await _authClient.Login(request);

                MainWindow mainWindow = _container.Resolve<MainWindow>();
                mainWindow.Show();

                CloseLoginWindow();
            }
            catch (Exception ex)
            {
                ErrorText = ex.Message;
            }
        }

        private void ExecuteOpenRegister()
        {
            RegisterWindow registerWindow = _container.Resolve<RegisterWindow>();
            registerWindow.Show();
            CloseLoginWindow();
        }

        private void CloseLoginWindow()
        {
            foreach (var window in System.Windows.Application.Current.Windows)
            {
                var w = window as System.Windows.Window;
                if (w != null && w.GetType() == typeof(LoginWindow))
                {
                    w.Close();
                    return;
                }
            }
        }
    }
}