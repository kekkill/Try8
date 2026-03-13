using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using InnovateTaskManagerApp.Application.Interfaces;
using InnovateTaskManagerApp.Application.Models;
using Prism.Commands;
using Prism.Mvvm;

namespace InnovateTaskManagerApp.UI.ViewModels
{
    public class ProcessesViewModel : BindableBase
    {
        private readonly IProcessesClient _processesClient;

        private ProcessResponse? _selectedProcess;
        private string _newName;
        private string _newDescription;
        private string _editName;
        private string _editDescription;
        private string _statusText;

        public ProcessesViewModel(IProcessesClient processesClient)
        {
            _processesClient = processesClient;

            Processes = new ObservableCollection<ProcessResponse>();

            _newName = string.Empty;
            _newDescription = string.Empty;

            _editName = string.Empty;
            _editDescription = string.Empty;

            _statusText = "Processes tab is ready.";

            RefreshCommand = new DelegateCommand(ExecuteRefresh);
            CreateCommand = new DelegateCommand(ExecuteCreate);
            UpdateCommand = new DelegateCommand(ExecuteUpdate);
            DeleteCommand = new DelegateCommand(ExecuteDelete);
            ClearSelectionCommand = new DelegateCommand(ExecuteClearSelection);
        }

        public ObservableCollection<ProcessResponse> Processes { get; }

        public ProcessResponse? SelectedProcess
        {
            get
            {
                return _selectedProcess;
            }
            set
            {
                bool changed = SetProperty(ref _selectedProcess, value);

                if (changed)
                {
                    FillEditFieldsFromSelectedProcess();
                }
            }
        }

        public string NewName
        {
            get
            {
                return _newName;
            }
            set
            {
                SetProperty(ref _newName, value);
            }
        }

        public string NewDescription
        {
            get
            {
                return _newDescription;
            }
            set
            {
                SetProperty(ref _newDescription, value);
            }
        }

        public string EditName
        {
            get
            {
                return _editName;
            }
            set
            {
                SetProperty(ref _editName, value);
            }
        }

        public string EditDescription
        {
            get
            {
                return _editDescription;
            }
            set
            {
                SetProperty(ref _editDescription, value);
            }
        }

        public string StatusText
        {
            get
            {
                return _statusText;
            }
            set
            {
                SetProperty(ref _statusText, value);
            }
        }

        public DelegateCommand RefreshCommand { get; }

        public DelegateCommand CreateCommand { get; }

        public DelegateCommand UpdateCommand { get; }

        public DelegateCommand DeleteCommand { get; }

        public DelegateCommand ClearSelectionCommand { get; }

        private async void ExecuteRefresh()
        {
            try
            {
                await LoadAllData();
                StatusText = "Processes loaded: " + Processes.Count + ".";
            }
            catch (Exception ex)
            {
                StatusText = "Load failed: " + ex.Message;
            }
        }

        private async void ExecuteCreate()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(NewName))
                {
                    StatusText = "Process name is required.";
                    return;
                }

                CreateProcessRequest request = new CreateProcessRequest();
                request.Name = NewName.Trim();
                request.Description = NormalizeOptionalText(NewDescription);

                ProcessResponse created = await _processesClient.Create(request);

                ResetCreateFields();
                await LoadAllData(created.Id);

                StatusText = "Process created. Id = " + created.Id;
            }
            catch (Exception ex)
            {
                StatusText = "Create failed: " + ex.Message;
            }
        }

        private async void ExecuteUpdate()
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

                int processId = SelectedProcess.Id;

                UpdateProcessRequest request = new UpdateProcessRequest();
                request.Name = EditName.Trim();
                request.Description = NormalizeOptionalText(EditDescription);

                await _processesClient.Update(processId, request);
                await LoadAllData(processId);

                StatusText = "Process updated. Id = " + processId;
            }
            catch (Exception ex)
            {
                StatusText = "Update failed: " + ex.Message;
            }
        }

        private async void ExecuteDelete()
        {
            try
            {
                if (SelectedProcess == null)
                {
                    StatusText = "Select a process first.";
                    return;
                }

                ProcessResponse processToDelete = SelectedProcess;
                int id = processToDelete.Id;

                await _processesClient.Delete(id);

                Processes.Remove(processToDelete);
                SelectedProcess = null;

                StatusText = "Process deleted. Id = " + id;
            }
            catch (Exception ex)
            {
                StatusText = "Delete failed: " + ex.Message;
            }
        }

        private void ExecuteClearSelection()
        {
            SelectedProcess = null;
            StatusText = "Selection cleared.";
        }

        private async Task LoadAllData(int? processIdToReselect = null)
        {
            int? selectedProcessId = processIdToReselect;

            if (!selectedProcessId.HasValue && SelectedProcess != null)
            {
                selectedProcessId = SelectedProcess.Id;
            }

            StatusText = "Loading processes...";

            List<ProcessResponse> items = await _processesClient.GetMyProcesses();

            Processes.Clear();

            foreach (ProcessResponse item in items)
            {
                Processes.Add(item);
            }

            SelectedProcess = null;

            if (selectedProcessId.HasValue)
            {
                ProcessResponse? processToSelect = FindProcessById(selectedProcessId.Value);

                if (processToSelect != null)
                {
                    SelectedProcess = processToSelect;
                }
            }
        }

        private ProcessResponse? FindProcessById(int id)
        {
            foreach (ProcessResponse process in Processes)
            {
                if (process.Id == id)
                {
                    return process;
                }
            }

            return null;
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

        private void ResetCreateFields()
        {
            NewName = string.Empty;
            NewDescription = string.Empty;
        }

        private void ResetEditFields()
        {
            EditName = string.Empty;
            EditDescription = string.Empty;
        }

        private string? NormalizeOptionalText(string? text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return null;
            }

            return text.Trim();
        }
    }
}