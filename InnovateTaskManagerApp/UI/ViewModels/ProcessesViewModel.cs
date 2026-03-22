using System.Collections.ObjectModel;
using System.Linq;
using InnovateTaskManagerApp.Application.Commands;
using InnovateTaskManagerApp.Application.Interfaces;
using InnovateTaskManagerApp.Application.Models;
using Prism.Mvvm;

namespace InnovateTaskManagerApp.UI.ViewModels
{
    public class ProcessesViewModel : BindableBase
    {
        private readonly IProcessesClient _processesClient;

        private ProcessResponse? _selectedProcess;
        private string _newName = string.Empty;
        private string _newDescription = string.Empty;
        private string _editName = string.Empty;
        private string _editDescription = string.Empty;
        private string _statusText = "Processes tab is ready.";
        private bool _isBusy;

        public ProcessesViewModel(IProcessesClient processesClient)
        {
            _processesClient = processesClient;

            Processes = new ObservableCollection<ProcessResponse>();
            SelectedProcessTasks = new ObservableCollection<ProcessTaskResponse>();

            RefreshCommand = new AsyncDelegateCommand(ExecuteRefreshAsync, CanExecuteCommands);
            CreateCommand = new AsyncDelegateCommand(ExecuteCreateAsync, CanExecuteCommands);
            UpdateCommand = new AsyncDelegateCommand(ExecuteUpdateAsync, CanExecuteCommands);
            DeleteCommand = new AsyncDelegateCommand(ExecuteDeleteAsync, CanExecuteCommands);
            ClearSelectionCommand = new AsyncDelegateCommand(ExecuteClearSelectionAsync, CanExecuteCommands);
        }

        public ObservableCollection<ProcessResponse> Processes { get; }
        public ObservableCollection<ProcessTaskResponse> SelectedProcessTasks { get; }

        public ProcessResponse? SelectedProcess
        {
            get { return _selectedProcess; }
            set
            {
                bool changed = SetProperty(ref _selectedProcess, value);
                if (changed)
                {
                    FillEditFieldsFromSelectedProcess();
                    RefreshSelectedProcessTasks();
                }
            }
        }

        public string NewName
        {
            get { return _newName; }
            set { SetProperty(ref _newName, value); }
        }

        public string NewDescription
        {
            get { return _newDescription; }
            set { SetProperty(ref _newDescription, value); }
        }

        public string EditName
        {
            get { return _editName; }
            set { SetProperty(ref _editName, value); }
        }

        public string EditDescription
        {
            get { return _editDescription; }
            set { SetProperty(ref _editDescription, value); }
        }

        public string StatusText
        {
            get { return _statusText; }
            set { SetProperty(ref _statusText, value); }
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

        public AsyncDelegateCommand RefreshCommand { get; }
        public AsyncDelegateCommand CreateCommand { get; }
        public AsyncDelegateCommand UpdateCommand { get; }
        public AsyncDelegateCommand DeleteCommand { get; }
        public AsyncDelegateCommand ClearSelectionCommand { get; }

        private bool CanExecuteCommands()
        {
            return !IsBusy;
        }

        private async Task ExecuteRefreshAsync()
        {
            try
            {
                IsBusy = true;
                StatusText = "Loading processes...";

                await LoadAllDataAsync();

                StatusText = "Processes loaded: " + Processes.Count + ".";
            }
            catch (Exception ex)
            {
                StatusText = "Load failed: " + ex.Message;
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task ExecuteCreateAsync()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(NewName))
                {
                    StatusText = "Process name is required.";
                    return;
                }

                IsBusy = true;

                CreateProcessRequest request = new CreateProcessRequest
                {
                    Name = NewName.Trim(),
                    Description = NormalizeOptionalText(NewDescription)
                };

                ProcessResponse created = await _processesClient.Create(request);

                ResetCreateFields();
                await LoadAllDataAsync(created.Id);

                StatusText = "Process created. Id = " + created.Id;
            }
            catch (Exception ex)
            {
                StatusText = "Create failed: " + ex.Message;
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task ExecuteUpdateAsync()
        {
            try
            {
                if (SelectedProcess == null)
                {
                    StatusText = "Select a process first.";
                    return;
                }

                if (string.IsNullOrWhiteSpace(EditName))
                {
                    StatusText = "Process name is required.";
                    return;
                }

                IsBusy = true;

                int processId = SelectedProcess.Id;

                UpdateProcessRequest request = new UpdateProcessRequest
                {
                    Name = EditName.Trim(),
                    Description = NormalizeOptionalText(EditDescription)
                };

                await _processesClient.Update(processId, request);
                await LoadAllDataAsync(processId);

                StatusText = "Process updated. Id = " + processId;
            }
            catch (Exception ex)
            {
                StatusText = "Update failed: " + ex.Message;
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task ExecuteDeleteAsync()
        {
            try
            {
                if (SelectedProcess == null)
                {
                    StatusText = "Select a process first.";
                    return;
                }

                IsBusy = true;

                int id = SelectedProcess.Id;
                await _processesClient.Delete(id);

                await LoadAllDataAsync();

                StatusText = "Process deleted. Id = " + id;
            }
            catch (Exception ex)
            {
                StatusText = "Delete failed: " + ex.Message;
            }
            finally
            {
                IsBusy = false;
            }
        }

        private Task ExecuteClearSelectionAsync()
        {
            SelectedProcess = null;
            StatusText = "Selection cleared.";
            return Task.CompletedTask;
        }

        private async Task LoadAllDataAsync(int? processIdToReselect = null)
        {
            int? selectedProcessId = processIdToReselect;

            if (!selectedProcessId.HasValue && SelectedProcess != null)
            {
                selectedProcessId = SelectedProcess.Id;
            }

            List<ProcessResponse> items = await _processesClient.GetMyProcesses();
            ReplaceCollection(Processes, items);

            SelectedProcess = null;

            if (selectedProcessId.HasValue)
            {
                ProcessResponse? processToSelect = Processes.FirstOrDefault(x => x.Id == selectedProcessId.Value);
                if (processToSelect != null)
                {
                    SelectedProcess = processToSelect;
                }
            }
        }

        private void FillEditFieldsFromSelectedProcess()
        {
            if (SelectedProcess == null)
            {
                ResetEditFields();
                return;
            }

            EditName = SelectedProcess.Name;
            EditDescription = SelectedProcess.Description ?? string.Empty;
        }

        private void RefreshSelectedProcessTasks()
        {
            if (SelectedProcess == null)
            {
                SelectedProcessTasks.Clear();
                return;
            }

            ReplaceCollection(SelectedProcessTasks, SelectedProcess.Tasks);
        }

        private void ResetCreateFields()
        {
            NewName = string.Empty;
            NewDescription = string.Empty;
        }

        private void ResetEditFields()
        {
            EditName = string.Empty;
            EditDescription = string.Empty;
            SelectedProcessTasks.Clear();
        }

        private static string? NormalizeOptionalText(string? text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return null;
            }

            return text.Trim();
        }

        private void RaiseCommands()
        {
            RefreshCommand.RaiseCanExecuteChanged();
            CreateCommand.RaiseCanExecuteChanged();
            UpdateCommand.RaiseCanExecuteChanged();
            DeleteCommand.RaiseCanExecuteChanged();
            ClearSelectionCommand.RaiseCanExecuteChanged();
        }

        private static void ReplaceCollection<T>(ObservableCollection<T> collection, IEnumerable<T> items)
        {
            collection.Clear();

            foreach (T item in items)
            {
                collection.Add(item);
            }
        }
    }
}