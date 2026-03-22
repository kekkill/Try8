using InnovateTaskManagerApp.Application.Commands;
using InnovateTaskManagerApp.Application.Interfaces;
using InnovateTaskManagerApp.Application.Services;
using Prism.Mvvm;

namespace InnovateTaskManagerApp.UI.ViewModels
{
    public class DebugViewModel : BindableBase
    {
        private readonly SystemClient _systemClient;
        private readonly IAuthClient _authClient;

        private string _outputText = string.Empty;
        private bool _isBusy;

        public DebugViewModel(SystemClient systemClient, IAuthClient authClient)
        {
            _systemClient = systemClient;
            _authClient = authClient;

            PingCommand = new AsyncDelegateCommand(ExecutePingAsync, CanExecuteCommands);
            MeCommand = new AsyncDelegateCommand(ExecuteMeAsync, CanExecuteCommands);
        }

        public string OutputText
        {
            get { return _outputText; }
            set { SetProperty(ref _outputText, value); }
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

        public AsyncDelegateCommand PingCommand { get; }
        public AsyncDelegateCommand MeCommand { get; }

        private bool CanExecuteCommands()
        {
            return !IsBusy;
        }

        private async Task ExecutePingAsync()
        {
            try
            {
                IsBusy = true;
                OutputText = "Calling /api/ping ...";

                var ping = await _systemClient.Ping();

                OutputText =
                    "Message: " + ping.Message + Environment.NewLine +
                    "ServerTimeUtc: " + ping.ServerTimeUtc.ToString("O");
            }
            catch (Exception ex)
            {
                OutputText = "Error: " + ex.Message;
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task ExecuteMeAsync()
        {
            try
            {
                IsBusy = true;
                OutputText = "Calling /api/auth/me ...";

                var me = await _authClient.GetMe();

                OutputText =
                    "UserId: " + me.UserId + Environment.NewLine +
                    "UserName: " + me.UserName + Environment.NewLine +
                    "Role: " + me.Role;
            }
            catch (Exception ex)
            {
                OutputText = "Error: " + ex.Message;
            }
            finally
            {
                IsBusy = false;
            }
        }

        private void RaiseCommands()
        {
            PingCommand.RaiseCanExecuteChanged();
            MeCommand.RaiseCanExecuteChanged();
        }
    }
}