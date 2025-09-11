using Client.Commands;
using Client.Services;
using Client.View;
using Client.ViewModel.Helper;
using Common.Dtos;
using Common.Enums;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Windows;

namespace Client.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly ObservatoryClient _client;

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

        private Dictionary<Guid, string> _telById = new Dictionary<Guid, string>();
        private Dictionary<Guid, string> _locById = new Dictionary<Guid, string>();

        public string SearchQuery { get; set; }

        // Chart properties required by LiveCharts2
        public ISeries[] Series { get; set; } = Array.Empty<ISeries>();
        public Axis[] XAxes { get; set; } = Array.Empty<Axis>();
        public Axis[] YAxes { get; set; } = Array.Empty<Axis>();
        public string[] StateLabels { get; set; } = Array.Empty<string>();

        public MainViewModel()
        {
            _client = new ObservatoryClient();
            Observatories = new ObservableCollection<ObservatoryViewModel>();
            Observatories.CollectionChanged += (s, e) => UpdateChartCounts();

            RefreshCommand = new RelayCommand(_ => LoadObservatories());
            AddNewCommand = new RelayCommand(_ => AddNewObservatory());
            ViewDetailsCommand = new RelayCommand(vm => ViewDetails((ObservatoryViewModel)vm));
            UpdateCommand = new RelayCommand(vm => UpdateObservatory((ObservatoryViewModel)vm));
            DeleteCommand = new RelayCommand(id => DeleteObservatory((Guid)id));
            AdvanceStateCommand = new RelayCommand(id => AdvanceState((Guid)id));
            SearchCommand = new RelayCommand(_ => SearchObservatories());

            LoadObservatories();
        }

        public void LoadObservatories()
        {
            var obsList = _client.GetAll();
            var teles = _client.GetAllTelescopes();
            var locs = _client.GetAllLocations();

            Telescopes = teles;
            Locations = locs;

            _telById = teles.ToDictionary(t => t.TelescopeId, t => t.Label);
            _locById = locs.ToDictionary(l => l.LocationId, l => $"{l.Latitude}, {l.Longitude}");

            Observatories.Clear();
            foreach (var o in obsList) Observatories.Add(MapToViewModel(o));

            UpdateChartCounts();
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

            editVm.OnSaved = createdDto =>
            {
                // optional callback (we already handle after dialog)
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
                if (!editVm.UseExistingTelescope)
                {
                    double prec = 0.0;
                    if (!double.TryParse(editVm.NewTelescopePrecision,
                                         NumberStyles.Float | NumberStyles.AllowThousands,
                                         CultureInfo.InvariantCulture,
                                         out prec))
                    {
                        prec = 0.0;
                    }

                    var newTel = new TelescopeDto
                    {
                        TelescopeId = Guid.NewGuid(),
                        Label = editVm.NewTelescopeLabel,
                        Type = editVm.NewTelescopeType,
                        Precision = prec
                    };

                    TelescopeDto createdTel = null;
                    try { createdTel = _client.CreateTelescope(newTel); }
                    catch { Telescopes.Add(newTel); createdTel = newTel; }

                    edited.TelescopeId = createdTel.TelescopeId;
                }

                if (!editVm.UseExistingLocation)
                {
                    double lat = 0, lng = 0;
                    double.TryParse(editVm.NewLocationLatitude, NumberStyles.Any, CultureInfo.InvariantCulture, out lat);
                    double.TryParse(editVm.NewLocationLongitude, NumberStyles.Any, CultureInfo.InvariantCulture, out lng);

                    var newLoc = new LocationDto
                    {
                        LocationId = Guid.NewGuid(),
                        Observatories = new List<Guid>(),
                        Latitude = lat,
                        Longitude = lng
                    };

                    LocationDto createdLoc = null;
                    try { createdLoc = _client.CreateLocation(newLoc); }
                    catch { Locations.Add(newLoc); createdLoc = newLoc; }

                    edited.LocationId = createdLoc.LocationId;
                }

                ObservatoryDto createdObs = null;
                try { createdObs = _client.CreateObservatory(edited); }
                catch { return; }

                RefreshLookupsIfNeeded(createdObs);
                Observatories.Add(MapToViewModel(createdObs));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Create failed: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }

            // Ensure full reload (keeps lookups consistent)
            LoadObservatories();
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
                AllTelescopes = Telescopes,
                AllLocations = Locations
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
                var index = Observatories.IndexOf(vm);
                if (index >= 0)
                {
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

        private void RefreshLookupsIfNeeded(ObservatoryDto updated)
        {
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
            UpdateChartCounts();
        }

        private void SearchObservatories()
        {
            var q = (SearchQuery ?? string.Empty).Trim();
            var all = _client.GetAll();
            var teles = _client.GetAllTelescopes();
            var locs = _client.GetAllLocations();

            _telById = teles.ToDictionary(t => t.TelescopeId, t => t.Label);
            _locById = locs.ToDictionary(l => l.LocationId, l => $"{l.Latitude}, {l.Longitude}");

            Observatories.Clear();

            foreach (var obs in all)
            {
                if (MatchesQuery(obs, q, _telById, _locById, teles, locs))
                {
                    Observatories.Add(MapToViewModel(obs));
                }
            }

            UpdateChartCounts();
        }

        private bool MatchesQuery(ObservatoryDto obs, string q, Dictionary<Guid, string> telById, Dictionary<Guid, string> locById,
                                  IEnumerable<TelescopeDto> telescopes = null, IEnumerable<LocationDto> locations = null)
        {
            if (string.IsNullOrWhiteSpace(q)) return true;
            q = q.Trim().ToLowerInvariant();

            if (!string.IsNullOrEmpty(obs.Name) && obs.Name.ToLowerInvariant().Contains(q)) return true;
            if (!string.IsNullOrEmpty(obs.ObservedObject) && obs.ObservedObject.ToLowerInvariant().Contains(q)) return true;
            if (obs.ObservationDate != DateTime.MinValue &&
                obs.ObservationDate.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture).ToLowerInvariant().Contains(q)) return true;
            if (!string.IsNullOrEmpty(obs.State.ToString()) && obs.State.ToString().ToLowerInvariant().Contains(q)) return true;

            if (telById != null && telById.TryGetValue(obs.TelescopeId, out var tlabel) && !string.IsNullOrEmpty(tlabel)
                && tlabel.ToLowerInvariant().Contains(q)) return true;

            if (locById != null && locById.TryGetValue(obs.LocationId, out var lstr) && !string.IsNullOrEmpty(lstr)
                && lstr.ToLowerInvariant().Contains(q)) return true;

            if (telescopes != null)
            {
                var t = telescopes.FirstOrDefault(x => x.TelescopeId == obs.TelescopeId);
                if (t != null)
                {
                    if (!string.IsNullOrEmpty(t.Type.ToString()) && t.Type.ToString().ToLowerInvariant().Contains(q)) return true;
                    if (t.Precision.ToString(CultureInfo.InvariantCulture).ToLowerInvariant().Contains(q)) return true;
                }
            }

            if (locations != null)
            {
                var l = locations.FirstOrDefault(x => x.LocationId == obs.LocationId);
                if (l != null)
                {
                    if (l.Latitude.ToString(CultureInfo.InvariantCulture).ToLowerInvariant().Contains(q)) return true;
                    if (l.Longitude.ToString(CultureInfo.InvariantCulture).ToLowerInvariant().Contains(q)) return true;
                }
            }

            return false;
        }

        // ----- chart update helper -----
        private void UpdateChartCounts()
        {
            // count by state
            var states = Enum.GetValues(typeof(ObservatoryState)).Cast<ObservatoryState>().ToArray();
            var counts = states.Select(s => (double)Observatories.Count(o => o.State == s)).ToArray();

            // labels are the enum names
            StateLabels = states.Select(s => s.ToString()).ToArray();

            // Column series with the counts (one column per state)
            Series = new ISeries[]
            {
                new ColumnSeries<double>
                {
                    Name = "Observatories by state",
                    Values = counts
                }
            };

            // X axis: categorical labels (states)
            XAxes = new Axis[]
            {
                new Axis
                {
                    Labels = StateLabels,
                    LabelsRotation = 10
                }
            };

            // Y axis: integer steps, start at 0
            var max = (counts.Length > 0) ? counts.Max() : 1;
            YAxes = new Axis[]
            {
                new Axis
                {
                    MinLimit = 0,
                    MaxLimit = Math.Max(max, 1) + 1, // give a little headroom
                    MinStep = 1
                }
            };

            // raise property changed for chart bindings
            OnPropertyChanged(nameof(Series));
            OnPropertyChanged(nameof(XAxes));
            OnPropertyChanged(nameof(YAxes));
            OnPropertyChanged(nameof(StateLabels));
        }

        // -------------------------
        // INotifyPropertyChanged
        // -------------------------
        public event System.ComponentModel.PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new System.ComponentModel.PropertyChangedEventArgs(name));
    }
}
