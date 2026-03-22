using System.Collections.ObjectModel;
using System.Linq;
using InnovateTaskManagerApp.Application.Commands;
using InnovateTaskManagerApp.Application.Interfaces;
using InnovateTaskManagerApp.Application.Models;
using InnovateTaskManagerApp.Application.Session;
using Prism.Mvvm;

namespace InnovateTaskManagerApp.UI.ViewModels
{
    public class TasksViewModel : BindableBase
    {
        private readonly ITasksClient _tasksClient;
        private readonly IPrioritiesClient _prioritiesClient;
        private readonly IProcessesClient _processesClient;
        private readonly IUsersClient _usersClient;
        private readonly AuthSession _session;

        private TaskResponse? _selectedTask;

        private string _newTitle = string.Empty;
        private string _newDescription = string.Empty;
        private int? _newPriorityId;
        private int? _newProcessId;
        private int? _newAssignedToUserId;
        private DateTime? _newDueDate;

        private string _editTitle = string.Empty;
        private string _editDescription = string.Empty;
        private string _editStatus = "New";
        private int? _editPriorityId;
        private int? _editProcessId;
        private int? _editAssignedToUserId;
        private DateTime? _editDueDate;

        private string _statusText = "Tasks tab is ready.";
        private bool _isBusy;

        public TasksViewModel(
            ITasksClient tasksClient,
            IPrioritiesClient prioritiesClient,
            IProcessesClient processesClient,
            IUsersClient usersClient,
            AuthSession session)
        {
            _tasksClient = tasksClient;
            _prioritiesClient = prioritiesClient;
            _processesClient = processesClient;
            _usersClient = usersClient;
            _session = session;

            Tasks = new ObservableCollection<TaskResponse>();
            AvailablePriorities = new ObservableCollection<PriorityResponse>();
            AvailableProcesses = new ObservableCollection<ProcessResponse>();
            AvailableWorkers = new ObservableCollection<UserLookupResponse>();
            AvailableStatuses = new ObservableCollection<string>
            {
                "New",
                "InProgress",
                "Done"
            };

            RefreshCommand = new AsyncDelegateCommand(ExecuteRefreshAsync, CanExecuteCommands);
            CreateCommand = new AsyncDelegateCommand(ExecuteCreateAsync, CanExecuteCommands);
            UpdateCommand = new AsyncDelegateCommand(ExecuteUpdateAsync, CanExecuteCommands);
            DeleteCommand = new AsyncDelegateCommand(ExecuteDeleteAsync, CanExecuteCommands);
            ClearSelectionCommand = new AsyncDelegateCommand(ExecuteClearSelectionAsync, CanExecuteCommands);
        }

        public ObservableCollection<TaskResponse> Tasks { get; }
        public ObservableCollection<PriorityResponse> AvailablePriorities { get; }
        public ObservableCollection<ProcessResponse> AvailableProcesses { get; }
        public ObservableCollection<UserLookupResponse> AvailableWorkers { get; }
        public ObservableCollection<string> AvailableStatuses { get; }

        public TaskResponse? SelectedTask
        {
            get { return _selectedTask; }
            set
            {
                bool changed = SetProperty(ref _selectedTask, value);
                if (changed)
                {
                    FillEditFieldsFromSelectedTask();
                }
            }
        }

        public string NewTitle
        {
            get { return _newTitle; }
            set { SetProperty(ref _newTitle, value); }
        }

        public string NewDescription
        {
            get { return _newDescription; }
            set { SetProperty(ref _newDescription, value); }
        }

        public int? NewPriorityId
        {
            get { return _newPriorityId; }
            set { SetProperty(ref _newPriorityId, value); }
        }

        public int? NewProcessId
        {
            get { return _newProcessId; }
            set { SetProperty(ref _newProcessId, value); }
        }

        public int? NewAssignedToUserId
        {
            get { return _newAssignedToUserId; }
            set { SetProperty(ref _newAssignedToUserId, value); }
        }

        public DateTime? NewDueDate
        {
            get { return _newDueDate; }
            set { SetProperty(ref _newDueDate, value); }
        }

        public string EditTitle
        {
            get { return _editTitle; }
            set { SetProperty(ref _editTitle, value); }
        }

        public string EditDescription
        {
            get { return _editDescription; }
            set { SetProperty(ref _editDescription, value); }
        }

        public string EditStatus
        {
            get { return _editStatus; }
            set { SetProperty(ref _editStatus, value); }
        }

        public int? EditPriorityId
        {
            get { return _editPriorityId; }
            set { SetProperty(ref _editPriorityId, value); }
        }

        public int? EditProcessId
        {
            get { return _editProcessId; }
            set { SetProperty(ref _editProcessId, value); }
        }

        public int? EditAssignedToUserId
        {
            get { return _editAssignedToUserId; }
            set { SetProperty(ref _editAssignedToUserId, value); }
        }

        public DateTime? EditDueDate
        {
            get { return _editDueDate; }
            set { SetProperty(ref _editDueDate, value); }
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

        public string CurrentRoleText
        {
            get { return _session.CurrentRole ?? "Unknown"; }
        }

        public bool IsWorker
        {
            get
            {
                return string.Equals(_session.CurrentRole, "Worker", StringComparison.OrdinalIgnoreCase);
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
                StatusText = "Loading task data...";

                await LoadReferenceDataAsync();
                await LoadTasksAsync();

                StatusText = $"Tasks loaded: {Tasks.Count}.";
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
                if (string.IsNullOrWhiteSpace(NewTitle))
                {
                    StatusText = "Title is required.";
                    return;
                }

                IsBusy = true;

                CreateTaskRequest request = new CreateTaskRequest
                {
                    Title = NewTitle.Trim(),
                    Description = NormalizeOptionalText(NewDescription),
                    PriorityId = NewPriorityId,
                    ProcessId = NewProcessId,
                    AssignedToUserId = ResolveAssignedUserIdForCreate(),
                    DueDate = NewDueDate
                };

                TaskResponse created = await _tasksClient.Create(request);

                ResetCreateFields();
                await LoadTasksAsync(created.Id);

                StatusText = "Task created. Id = " + created.Id;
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
                if (SelectedTask == null)
                {
                    StatusText = "Select a task first.";
                    return;
                }

                if (string.IsNullOrWhiteSpace(EditTitle))
                {
                    StatusText = "Edit title is required.";
                    return;
                }

                if (string.IsNullOrWhiteSpace(EditStatus))
                {
                    StatusText = "Select a status.";
                    return;
                }

                IsBusy = true;

                int taskId = SelectedTask.Id;

                UpdateTaskRequest request = new UpdateTaskRequest
                {
                    Title = EditTitle.Trim(),
                    Description = NormalizeOptionalText(EditDescription),
                    Status = EditStatus,
                    PriorityId = EditPriorityId,
                    ProcessId = EditProcessId,
                    AssignedToUserId = ResolveAssignedUserIdForUpdate(),
                    DueDate = EditDueDate
                };

                await _tasksClient.Update(taskId, request);
                await LoadTasksAsync(taskId);

                StatusText = "Task updated. Id = " + taskId;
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
                if (SelectedTask == null)
                {
                    StatusText = "Select a task first.";
                    return;
                }

                IsBusy = true;

                int id = SelectedTask.Id;
                await _tasksClient.Delete(id);

                await LoadTasksAsync();
                StatusText = "Task deleted. Id = " + id;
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
            SelectedTask = null;
            StatusText = "Selection cleared.";
            return Task.CompletedTask;
        }

        private async Task LoadReferenceDataAsync()
        {
            List<PriorityResponse> priorities = await _prioritiesClient.GetAll();
            ReplaceCollection(AvailablePriorities, priorities);

            List<ProcessResponse> processes = await _processesClient.GetMyProcesses();
            ReplaceCollection(AvailableProcesses, processes);

            if (IsWorker)
            {
                AvailableWorkers.Clear();

                if (_session.CurrentUserId.HasValue)
                {
                    AvailableWorkers.Add(new UserLookupResponse
                    {
                        Id = _session.CurrentUserId.Value,
                        UserName = _session.CurrentUser?.UserName ?? "Me",
                        Role = _session.CurrentRole ?? "Worker"
                    });

                    NewAssignedToUserId = _session.CurrentUserId.Value;
                    if (SelectedTask == null)
                    {
                        EditAssignedToUserId = _session.CurrentUserId.Value;
                    }
                }
            }
            else
            {
                List<UserLookupResponse> workers = await _usersClient.GetWorkers();
                ReplaceCollection(AvailableWorkers, workers);
            }
        }

        private async Task LoadTasksAsync(int? taskIdToReselect = null)
        {
            int? selectedTaskId = taskIdToReselect;

            if (!selectedTaskId.HasValue && SelectedTask != null)
            {
                selectedTaskId = SelectedTask.Id;
            }

            List<TaskResponse> tasks = await _tasksClient.GetMyTasks();
            ReplaceCollection(Tasks, tasks);

            SelectedTask = null;

            if (selectedTaskId.HasValue)
            {
                TaskResponse? taskToSelect = Tasks.FirstOrDefault(x => x.Id == selectedTaskId.Value);
                if (taskToSelect != null)
                {
                    SelectedTask = taskToSelect;
                }
            }
        }

        private int? ResolveAssignedUserIdForCreate()
        {
            if (IsWorker)
            {
                return _session.CurrentUserId;
            }

            return NewAssignedToUserId;
        }

        private int? ResolveAssignedUserIdForUpdate()
        {
            if (SelectedTask == null)
            {
                return null;
            }

            if (IsWorker)
            {
                return _session.CurrentUserId ?? SelectedTask.AssignedToUserId;
            }

            return EditAssignedToUserId ?? SelectedTask.AssignedToUserId;
        }

        private void FillEditFieldsFromSelectedTask()
        {
            if (SelectedTask == null)
            {
                ResetEditFields();
                return;
            }

            EditTitle = SelectedTask.Title;
            EditDescription = SelectedTask.Description ?? string.Empty;
            EditStatus = string.IsNullOrWhiteSpace(SelectedTask.Status) ? "New" : SelectedTask.Status;
            EditPriorityId = SelectedTask.PriorityId;
            EditProcessId = SelectedTask.ProcessId;
            EditAssignedToUserId = SelectedTask.AssignedToUserId;
            EditDueDate = SelectedTask.DueDate;
        }

        private void ResetCreateFields()
        {
            NewTitle = string.Empty;
            NewDescription = string.Empty;
            NewPriorityId = null;
            NewProcessId = null;
            NewDueDate = null;

            if (IsWorker)
            {
                NewAssignedToUserId = _session.CurrentUserId;
            }
            else
            {
                NewAssignedToUserId = null;
            }
        }

        private void ResetEditFields()
        {
            EditTitle = string.Empty;
            EditDescription = string.Empty;
            EditStatus = "New";
            EditPriorityId = null;
            EditProcessId = null;
            EditDueDate = null;

            if (IsWorker)
            {
                EditAssignedToUserId = _session.CurrentUserId;
            }
            else
            {
                EditAssignedToUserId = null;
            }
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