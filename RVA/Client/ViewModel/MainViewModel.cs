using Client.Commands;
using Client.Services;
using Client.View;
using Client.ViewModel.Helper;
using Common.Dtos;
using System.Collections.ObjectModel;
using System.Windows;

namespace Client.ViewModels
{
    public class MainViewModel
    {
        private readonly ObservatoryClient _client;

        public ObservableCollection<ObservatoryDto> Observatories { get; set; }

        public RelayCommand RefreshCommand { get; }
        public RelayCommand UpdateCommand { get; }
        public RelayCommand DeleteCommand { get; }
        public RelayCommand AdvanceStateCommand { get; }
        public RelayCommand SearchCommand { get; }

        public string SearchQuery { get; set; }

        public MainViewModel()
        {
            _client = new ObservatoryClient();
            Observatories = new ObservableCollection<ObservatoryDto>();

            RefreshCommand = new RelayCommand(_ => LoadObservatories());
            UpdateCommand = new RelayCommand(dto => UpdateObservatory((ObservatoryDto)dto));
            DeleteCommand = new RelayCommand(id => DeleteObservatory((Guid)id));
            AdvanceStateCommand = new RelayCommand(id => AdvanceState((Guid)id));
            SearchCommand = new RelayCommand(_ => SearchObservatories());

            LoadObservatories();
        }

        private void LoadObservatories()
        {
            Observatories.Clear();
            foreach (var obs in _client.GetAll())
                Observatories.Add(obs);
        }

        private void UpdateObservatory(ObservatoryDto dto)
        {
            if (dto == null) return;

            var editCopy = CloneDto(dto);

            var editWindow = new EditObservatoryWindow
            {
                Owner = Application.Current.MainWindow,
                DataContext = new EditObservatoryViewModel(editCopy)
            };

            var result = editWindow.ShowDialog();
            if (result != true) return;

            var vm = (EditObservatoryViewModel)editWindow.DataContext;
            var edited = vm.EditedObservatory;

            try
            {
                var updated = _client.Update(edited);

                var index = Observatories.IndexOf(dto);
                if (index >= 0)
                {
                    Observatories[index] = updated;
                }
                else
                {
                    LoadObservatories();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Update failed: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private ObservatoryDto CloneDto(ObservatoryDto src)
        {
            if (src == null) return null;

            return new ObservatoryDto
            {
                Id = src.Id,
                Name = src.Name,
                ObservedObject = src.ObservedObject,
                ObservationDate = src.ObservationDate,
                State = src.State,
                UtilizedTelescope = src.UtilizedTelescope == null ? null : new TelescopeDto
                {
                    Type = src.UtilizedTelescope.Type,
                    Label = src.UtilizedTelescope.Label,
                    Precision = src.UtilizedTelescope.Precision
                },
                ObservatoryLocation = src.ObservatoryLocation == null ? null : new LocationDto
                {
                    Latitude = src.ObservatoryLocation.Latitude,
                    Longitude = src.ObservatoryLocation.Longitude
                }
            };
        }

        private void DeleteObservatory(Guid id)
        {
            _client.Delete(id);
            LoadObservatories();
        }

        private void AdvanceState(Guid id)
        {
            _client.AdvanceState(id);
            LoadObservatories();
        }

        private void SearchObservatories()
        {
            Observatories.Clear();
            var result = _client.Search(SearchQuery ?? string.Empty);
            foreach (var obs in result)
                Observatories.Add(obs);
        }
    }
}
