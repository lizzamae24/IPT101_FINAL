using System.Collections.ObjectModel;
using System.Windows.Input;
using NobleFinalFramework.Commands;
using NobleFinalFramework.DTOs;
using NobleFinalFramework.Queries;
using NobleFinalSensor.Commands;
using NobleFinalSensor.Stores;

namespace NobleFinalSensor.ViewModels
{
    public class SensorListViewModel : ViewModelBase
    {
        private readonly SensorStore _store;
        private readonly ISensorQueryService? _queryService;
        private readonly ISensorCommandService? _commandService;
        private readonly MainViewModel? _mainViewModel;
        private SensorDTO? _selectedSensor;
        private bool _isLoading;

        public ObservableCollection<SensorDTO> Sensors => _store.Sensors;

        public SensorDTO? SelectedSensor
        {
            get => _selectedSensor;
            set => SetProperty(ref _selectedSensor, value);
        }

        public bool IsLoading
        {
            get => _isLoading;
            set => SetProperty(ref _isLoading, value);
        }

        public ICommand AddSensorCommand { get; }
        public ICommand EditSensorCommand { get; }
        public ICommand DeleteSensorCommand { get; }

        public SensorListViewModel(SensorStore store, ISensorQueryService? queryService = null, ISensorCommandService? commandService = null, MainViewModel? mainViewModel = null)
        {
            _store = store;
            _queryService = queryService;
            _commandService = commandService;
            _mainViewModel = mainViewModel;

            AddSensorCommand = new RelayCommand(_ => AddSensor());
            EditSensorCommand = new RelayCommand(_ => EditSensor(), _ => SelectedSensor != null);
            DeleteSensorCommand = new RelayCommand(async _ => await DeleteSensorAsync(), _ => SelectedSensor != null);
        }

        public async Task LoadSensorsAsync()
        {
            if (_queryService == null) return;

            IsLoading = true;
            try
            {
                var sensors = await _queryService.GetAllSensorsAsync();
                _store.LoadSensors(sensors);
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void AddSensor()
        {
            _mainViewModel?.NavigateToAddSensor();
        }

        private void EditSensor()
        {
            if (SelectedSensor != null)
            {
                _mainViewModel?.NavigateToEditSensor(SelectedSensor.Id);
            }
        }

        private async Task DeleteSensorAsync()
        {
            if (_commandService == null || SelectedSensor == null) return;

            var result = System.Windows.MessageBox.Show(
                $"Are you sure you want to delete sensor '{SelectedSensor.Name}'?",
                "Confirm Delete",
                System.Windows.MessageBoxButton.YesNo,
                System.Windows.MessageBoxImage.Warning);

            if (result == System.Windows.MessageBoxResult.Yes)
            {
                await _commandService.DeleteSensorAsync(SelectedSensor.Id);
                await LoadSensorsAsync();
            }
        }
    }
}