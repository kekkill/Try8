using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using InnovateTaskManagerApp.Application.Interfaces;
using InnovateTaskManagerApp.Application.Models;
using Prism.Commands;
using Prism.Mvvm;

namespace InnovateTaskManagerApp.UI.ViewModels
{
    public class TasksViewModel : BindableBase
    {
        private readonly ITasksClient _tasksClient;
        private readonly IPrioritiesClient _prioritiesClient;

        private TaskResponse? _selectedTask;

        private string _newTitle;
        private string _newDescription;
        private int? _newPriorityId;

        private string _editTitle;
        private string _editDescription;
        private string _editStatus;
        private int? _editPriorityId;

        private string _statusText;

        public TasksViewModel(ITasksClient tasksClient, IPrioritiesClient prioritiesClient)
        {
            _tasksClient = tasksClient;
            _prioritiesClient = prioritiesClient;

            Tasks = new ObservableCollection<TaskResponse>();
            AvailablePriorities = new ObservableCollection<PriorityResponse>();
            AvailableStatuses = new ObservableCollection<string>();

            AvailableStatuses.Add("New");
            AvailableStatuses.Add("InProgress");
            AvailableStatuses.Add("Done");

            _newTitle = string.Empty;
            _newDescription = string.Empty;
            _newPriorityId = null;

            _editTitle = string.Empty;
            _editDescription = string.Empty;
            _editStatus = "New";
            _editPriorityId = null;

            _statusText = "Tasks tab is ready.";

            RefreshCommand = new DelegateCommand(ExecuteRefresh);
            CreateCommand = new DelegateCommand(ExecuteCreate);
            UpdateCommand = new DelegateCommand(ExecuteUpdate);
            DeleteCommand = new DelegateCommand(ExecuteDelete);
            ClearSelectionCommand = new DelegateCommand(ExecuteClearSelection);
        }

        public ObservableCollection<TaskResponse> Tasks { get; }

        public ObservableCollection<PriorityResponse> AvailablePriorities { get; }

        public ObservableCollection<string> AvailableStatuses { get; }

        public TaskResponse? SelectedTask
        {
            get
            {
                return _selectedTask;
            }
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
            get
            {
                return _newTitle;
            }
            set
            {
                SetProperty(ref _newTitle, value);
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

        public int? NewPriorityId
        {
            get
            {
                return _newPriorityId;
            }
            set
            {
                SetProperty(ref _newPriorityId, value);
            }
        }

        public string EditTitle
        {
            get
            {
                return _editTitle;
            }
            set
            {
                SetProperty(ref _editTitle, value);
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

        public string EditStatus
        {
            get
            {
                return _editStatus;
            }
            set
            {
                SetProperty(ref _editStatus, value);
            }
        }

        public int? EditPriorityId
        {
            get
            {
                return _editPriorityId;
            }
            set
            {
                SetProperty(ref _editPriorityId, value);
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
                StatusText =
                    "Tasks loaded: " + Tasks.Count +
                    ". Priorities loaded: " + AvailablePriorities.Count + ".";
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
                if (string.IsNullOrWhiteSpace(NewTitle))
                {
                    StatusText = "Title is required.";
                    return;
                }

                CreateTaskRequest request = new CreateTaskRequest();
                request.Title = NewTitle.Trim();
                request.Description = NormalizeOptionalText(NewDescription);
                request.PriorityId = NewPriorityId;

                TaskResponse created = await _tasksClient.Create(request);

                Tasks.Insert(0, created);
                SelectedTask = created;

                ResetCreateFields();

                StatusText = "Task created. Id = " + created.Id;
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

                int taskId = SelectedTask.Id;

                UpdateTaskRequest request = new UpdateTaskRequest();
                request.Title = EditTitle.Trim();
                request.Description = NormalizeOptionalText(EditDescription);
                request.Status = EditStatus;
                request.PriorityId = EditPriorityId;

                await _tasksClient.Update(taskId, request);
                await LoadAllData(taskId);

                StatusText = "Task updated. Id = " + taskId;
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
                if (SelectedTask == null)
                {
                    StatusText = "Select a task first.";
                    return;
                }

                TaskResponse taskToDelete = SelectedTask;
                int id = taskToDelete.Id;

                await _tasksClient.Delete(id);

                Tasks.Remove(taskToDelete);
                SelectedTask = null;

                StatusText = "Task deleted. Id = " + id;
            }
            catch (Exception ex)
            {
                StatusText = "Delete failed: " + ex.Message;
            }
        }

        private void ExecuteClearSelection()
        {
            SelectedTask = null;
            StatusText = "Selection cleared.";
        }

        private async System.Threading.Tasks.Task LoadAllData(int? taskIdToReselect = null)
        {
            int? selectedTaskId = taskIdToReselect;

            if (!selectedTaskId.HasValue && SelectedTask != null)
            {
                selectedTaskId = SelectedTask.Id;
            }

            StatusText = "Loading priorities...";
            List<PriorityResponse> priorities = await _prioritiesClient.GetAll();

            AvailablePriorities.Clear();
            foreach (PriorityResponse priority in priorities)
            {
                AvailablePriorities.Add(priority);
            }

            StatusText = "Loading tasks...";
            List<TaskResponse> tasks = await _tasksClient.GetMyTasks();

            Tasks.Clear();
            foreach (TaskResponse task in tasks)
            {
                Tasks.Add(task);
            }

            SelectedTask = null;

            if (selectedTaskId.HasValue)
            {
                TaskResponse? taskToSelect = FindTaskById(selectedTaskId.Value);
                if (taskToSelect != null)
                {
                    SelectedTask = taskToSelect;
                }
            }
        }

        private TaskResponse? FindTaskById(int id)
        {
            foreach (TaskResponse task in Tasks)
            {
                if (task.Id == id)
                {
                    return task;
                }
            }

            return null;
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
            EditStatus = string.IsNullOrWhiteSpace(SelectedTask.Status)
                ? "New"
                : SelectedTask.Status;
            EditPriorityId = SelectedTask.PriorityId;
        }

        private void ResetCreateFields()
        {
            NewTitle = string.Empty;
            NewDescription = string.Empty;
            NewPriorityId = null;
        }

        private void ResetEditFields()
        {
            EditTitle = string.Empty;
            EditDescription = string.Empty;
            EditStatus = "New";
            EditPriorityId = null;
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