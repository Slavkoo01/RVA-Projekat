using Client.Commands;
using Client.Services;
using Client.View;
using Client.ViewModel.Helper;
using Common.Dtos;
using Common.Enums;
using System.Collections.ObjectModel;
using System.Windows;

namespace Client.ViewModels
{
    public class MainViewModel
    {
        private readonly ObservatoryClient _client;

        // collection of wrappers displayed in the DataGrid
        public ObservableCollection<ObservatoryViewModel> Observatories { get; set; }
        public List<TelescopeDto> Telescopes { get; private set; }
        public List<LocationDto> Locations { get; private set; }

        public RelayCommand RefreshCommand { get; }
        public RelayCommand AddNewCommand { get; }
        public RelayCommand ViewDetailsCommand { get; }
        public RelayCommand UpdateCommand { get; }
        public RelayCommand DeleteCommand { get; }
        public RelayCommand AdvanceStateCommand { get; }
        public RelayCommand SearchCommand { get; }


        // cached lookup maps filled on LoadObservatories (or Refresh)
        private Dictionary<Guid, string> _telById = new Dictionary<Guid, string>();
        private Dictionary<Guid, string> _locById = new Dictionary<Guid, string>();

        public string SearchQuery { get; set; }

        public MainViewModel()
        {
            _client = new ObservatoryClient();
            Observatories = new ObservableCollection<ObservatoryViewModel>();

            RefreshCommand = new RelayCommand(_ => LoadObservatories());
            AddNewCommand = new RelayCommand(_ => AddNewObservatory());
            ViewDetailsCommand = new RelayCommand(vm => ViewDetails((ObservatoryViewModel)vm));
            UpdateCommand = new RelayCommand(vm => UpdateObservatory((ObservatoryViewModel)vm));
            DeleteCommand = new RelayCommand(id => DeleteObservatory((Guid)id));
            AdvanceStateCommand = new RelayCommand(id => AdvanceState((Guid)id));
            SearchCommand = new RelayCommand(_ => SearchObservatories());

            LoadObservatories();
        }

        private void LoadObservatories()
        {
            // 1) Bulk fetch observatories, telescopes and locations from server
            var obsList = _client.GetAll();
            var teles = _client.GetAllTelescopes();
            var locs = _client.GetAllLocations();

            // >>> Ovde dopuni javne liste da bi edit prozor imao podatke
            Telescopes = teles;
            Locations = locs;

            // 2) Build fast lookup dictionaries
            _telById = teles.ToDictionary(t => t.TelescopeId, t => t.Label);
            _locById = locs.ToDictionary(l => l.LocationId, l => $"{l.Latitude}, {l.Longitude}");

            // 3) Map observatories to wrapper viewmodels with labels
            Observatories.Clear();
            foreach (var o in obsList)
            {
                Observatories.Add(MapToViewModel(o));
            }
        }


        private ObservatoryViewModel MapToViewModel(ObservatoryDto o)
        {
            var vm = new ObservatoryViewModel(o)
            {
                TelescopeLabel = _telById.TryGetValue(o.TelescopeId, out var tlabel) ? tlabel : "(unknown)",
                LocationDisplay = _locById.TryGetValue(o.LocationId, out var lstr) ? lstr : "(no location)"
            };
            return vm;
        }

        private void AddNewObservatory()
        {
            // napravi "prazan" DTO
            var dto = new ObservatoryDto
            {
                Id = Guid.NewGuid(),
                Name = string.Empty,
                ObservedObject = string.Empty,
                ObservationDate = DateTime.Now,
                TelescopeId = Telescopes.FirstOrDefault()?.TelescopeId ?? Guid.Empty,
                LocationId = Locations.FirstOrDefault()?.LocationId ?? Guid.Empty,
                State = ObservatoryState.INACTIVE
            };

            var editVm = new EditObservatoryViewModel(dto)
            {
                AllTelescopes = Telescopes,
                AllLocations = Locations,
                UseExistingTelescope = Telescopes.Any(),
                UseExistingLocation = Locations.Any()
            };

            var win = new EditObservatoryWindow
            {
                Owner = Application.Current.MainWindow,
                DataContext = editVm
            };

            var result = win.ShowDialog();
            if (result != true) return;

            var edited = editVm.EditedObservatory;

            try
            {
                // Ako su korisnik kreirao nove zavisne entitete, kreiraj ih na serveru (ili lokalu)
                if (!editVm.UseExistingTelescope)
                {
                    // parse precision safely
                    double prec = 0.0;
                    if (!double.TryParse(editVm.NewTelescopePrecision,
                                         System.Globalization.NumberStyles.Float | System.Globalization.NumberStyles.AllowThousands,
                                         System.Globalization.CultureInfo.InvariantCulture,
                                         out prec))
                    {
                        prec = 0.0; // ili neki drugi default
                    }

                    var newTel = new TelescopeDto
                    {
                        TelescopeId = Guid.NewGuid(),
                        Label = editVm.NewTelescopeLabel,
                        Type = editVm.NewTelescopeType,
                        Precision = prec   // <--- postavljeno
                    };

                    TelescopeDto createdTel = null;
                    try
                    {
                        createdTel = _client.CreateTelescope(newTel);
                    }
                    catch
                    {
                        // fallback: dodaj lokalno
                        Telescopes.Add(newTel);
                        createdTel = newTel;
                    }

                    edited.TelescopeId = createdTel.TelescopeId;
                }

                if (!editVm.UseExistingLocation)
                {
                    double lat = 0, lng = 0;
                    double.TryParse(editVm.NewLocationLatitude, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out lat);
                    double.TryParse(editVm.NewLocationLongitude, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out lng);

                    var newLoc = new LocationDto
                    {
                        LocationId = Guid.NewGuid(),
                        Observatories = new List<Guid>(),
                        Latitude = lat,
                        Longitude = lng
                    };

                    LocationDto createdLoc = null;
                    try
                    {
                        createdLoc = _client.CreateLocation(newLoc);
                    }
                    catch
                    {
                        Locations.Add(newLoc);
                        createdLoc = newLoc;
                    }

                    edited.LocationId = createdLoc.LocationId;
                }

                // sada kreiraj sam observatory
                ObservatoryDto createdObs = null;
                try
                {
                    createdObs = _client.CreateObservatory(edited);
                }
                catch
                {
                    // fallback: ne postoji server create -> osveži lokalno
                    LoadObservatories();
                    return;
                }

                // osveži prikaz: insert novi element
                RefreshLookupsIfNeeded(createdObs);
                Observatories.Add(MapToViewModel(createdObs));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Create failed: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        private void ViewDetails(ObservatoryViewModel vm)
        {
            if (vm == null) return;

            var copy = CloneDto(vm.Dto);
            var editVm = new EditObservatoryViewModel(copy, isReadOnly: true)
            {
                AllTelescopes = Telescopes,
                AllLocations = Locations
            };

            var window = new EditObservatoryWindow
            {
                Owner = Application.Current.MainWindow,
                DataContext = editVm
            };

            window.ShowDialog();
        }


        private void UpdateObservatory(ObservatoryViewModel vm)
        {
            if (vm == null) return;

            var editCopy = CloneDto(vm.Dto);

            var editVm = new EditObservatoryViewModel(editCopy)
            {
                AllTelescopes = Telescopes,   // ovo pretpostavljam da već imaš učitano u MainViewModel
                AllLocations = Locations      // isto za lokacije
            };

            var editWindow = new EditObservatoryWindow
            {
                Owner = Application.Current.MainWindow,
                DataContext = editVm
            };

            var result = editWindow.ShowDialog();
            if (result != true) return;

            var edited = editVm.EditedObservatory;

            try
            {
                var updated = _client.Update(edited);

                // update local wrapper: replace the old vm with new wrapper built from updated DTO
                var index = Observatories.IndexOf(vm);
                if (index >= 0)
                {
                    // ensure lookups contain updated telescope/location (if ids changed)
                    RefreshLookupsIfNeeded(updated);

                    Observatories[index] = MapToViewModel(updated);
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


        // If telescope/location ids changed in returned DTO, refresh dictionaries from service
        private void RefreshLookupsIfNeeded(ObservatoryDto updated)
        {
            // Quick guard: if we don't have the telescope or location keys, re-fetch and rebuild
            if (!_telById.ContainsKey(updated.TelescopeId) || !_locById.ContainsKey(updated.LocationId))
            {
                var teles = _client.GetAllTelescopes();
                var locs = _client.GetAllLocations();
                _telById = teles.ToDictionary(t => t.TelescopeId, t => t.Label);
                _locById = locs.ToDictionary(l => l.LocationId, l => $"{l.Latitude}, {l.Longitude}");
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
                TelescopeId = src.TelescopeId,
                LocationId = src.LocationId,
                State = src.State
            };
        }

        private void DeleteObservatory(Guid id)
        {
            _client.Delete(id);
            LoadObservatories();
        }

        private void AdvanceState(Guid id)
        {
            var updated = _client.AdvanceState(id);
            if (updated != null)
            {
                // replace local wrapper for that observatory
                var idx = Observatories.ToList().FindIndex(v => v.Id == id);
                if (idx >= 0)
                {
                    RefreshLookupsIfNeeded(updated);
                    Observatories[idx] = MapToViewModel(updated);
                }
                else
                {
                    LoadObservatories();
                }
            }
            else
            {
                LoadObservatories();
            }
        }

        private void SearchObservatories()
        {
            Observatories.Clear();
            var result = _client.Search(SearchQuery ?? string.Empty);

            // ensure we have lookups
            if (_telById == null || _locById == null)
            {
                var teles = _client.GetAllTelescopes();
                var locs = _client.GetAllLocations();
                _telById = teles.ToDictionary(t => t.TelescopeId, t => t.Label);
                _locById = locs.ToDictionary(l => l.LocationId, l => $"{l.Latitude}, {l.Longitude}");
            }

            foreach (var obs in result)
            {
                Observatories.Add(MapToViewModel(obs));
            }
        }
    }
}
