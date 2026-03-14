using InnovateTaskManagerApp.Application.Interfaces;
using InnovateTaskManagerApp.Application.Models;
using Prism.Commands;
using Prism.Mvvm;
using System.Collections.ObjectModel;

namespace InnovateTaskManagerApp.UI.ViewModels
{
    public class PrioritiesViewModel : BindableBase
    {
        private readonly IPrioritiesClient _prioritiesClient;

        private string _newPriorityName = string.Empty;
        private int _newPriorityLevel = 1;
        private string _statusMessage = string.Empty;
        private PriorityResponse? _selectedPriority;

        public PrioritiesViewModel(IPrioritiesClient prioritiesClient)
        {
            _prioritiesClient = prioritiesClient;

            LoadCommand = new DelegateCommand(async () => await Load());
            CreateCommand = new DelegateCommand(async () => await Create());
        }

        public ObservableCollection<PriorityResponse> Priorities { get; } =
            new ObservableCollection<PriorityResponse>();

        public string NewPriorityName
        {
            get { return _newPriorityName; }
            set { SetProperty(ref _newPriorityName, value); }
        }

        public int NewPriorityLevel
        {
            get { return _newPriorityLevel; }
            set { SetProperty(ref _newPriorityLevel, value); }
        }

        public string StatusMessage
        {
            get { return _statusMessage; }
            set { SetProperty(ref _statusMessage, value); }
        }

        public PriorityResponse? SelectedPriority
        {
            get { return _selectedPriority; }
            set { SetProperty(ref _selectedPriority, value); }
        }

        public DelegateCommand LoadCommand { get; }

        public DelegateCommand CreateCommand { get; }

        public async Task Load()
        {
            try
            {
                StatusMessage = string.Empty;

                var items = await _prioritiesClient.GetAll();

                Priorities.Clear();

                foreach (PriorityResponse item in items)
                {
                    Priorities.Add(item);
                }

                StatusMessage = "Priorities loaded successfully.";
            }
            catch (Exception ex)
            {
                StatusMessage = "Load failed: " + ex.Message;
            }
        }

        public async Task Create()
        {
            try
            {
                StatusMessage = string.Empty;

                CreatePriorityRequest request = new CreatePriorityRequest
                {
                    Name = NewPriorityName,
                    Level = NewPriorityLevel
                };

                PriorityResponse created = await _prioritiesClient.Create(request);

                Priorities.Add(created);

                NewPriorityName = string.Empty;
                NewPriorityLevel = 1;

                StatusMessage = "Priority created successfully.";
            }
            catch (Exception ex)
            {
                StatusMessage = "Create failed: " + ex.Message;
            }
        }
    }
}