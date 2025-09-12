// MainViewModel.cs
using Client.Commands;
using Client.Services;
using Client.View;
using Client.ViewModel.Commands;
using Client.ViewModel.Helper;
using Common.Dtos;
using Common.Enums;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Windows;

namespace Client.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly ObservatoryClient _client;
        private readonly ViewModel.Commands.CommandManager _commandManager = new ViewModel.Commands.CommandManager();

        // Observatories & Satellites
        public ObservableCollection<ObservatoryViewModel> Observatories { get; set; }
        public ObservableCollection<SatelliteDto> Satellites { get; } = new ObservableCollection<SatelliteDto>();

        public List<TelescopeDto> Telescopes { get; private set; } = new List<TelescopeDto>();
        public List<LocationDto> Locations { get; private set; } = new List<LocationDto>();

        // Commands
        public RelayCommand RefreshCommand { get; }
        public RelayCommand AddNewCommand { get; }
        public RelayCommand ViewDetailsCommand { get; }
        public RelayCommand UpdateCommand { get; }
        public RelayCommand DeleteCommand { get; }
        public RelayCommand AdvanceStateCommand { get; }
        public RelayCommand SearchCommand { get; }
        public RelayCommand AddSatellite { get; }

        // Satellite commands (view/edit/delete)
        public RelayCommand ViewSatelliteCommand { get; }
        public RelayCommand EditSatelliteCommand { get; }
        public RelayCommand DeleteSatelliteCommand { get; }

        public RelayCommand UndoCommand { get; }
        public RelayCommand RedoCommand { get; }

        public bool CanUndo => _commandManager.CanUndo;
        public bool CanRedo => _commandManager.CanRedo;

        private Dictionary<Guid, string> _telById = new Dictionary<Guid, string>();
        private Dictionary<Guid, string> _locById = new Dictionary<Guid, string>();

        public string SearchQuery { get; set; }

        // Chart properties required by LiveCharts2
        private ISeries[] _series = Array.Empty<ISeries>();
        public ISeries[] Series
        {
            get => _series;
            set { _series = value; OnPropertyChanged(nameof(Series)); }
        }

        private Axis[] _xAxes = Array.Empty<Axis>();
        public Axis[] XAxes
        {
            get => _xAxes;
            set { _xAxes = value; OnPropertyChanged(nameof(XAxes)); }
        }

        private Axis[] _yAxes = Array.Empty<Axis>();
        public Axis[] YAxes
        {
            get => _yAxes;
            set { _yAxes = value; OnPropertyChanged(nameof(YAxes)); }
        }

        private string[] _stateLabels = Array.Empty<string>();
        public string[] StateLabels
        {
            get => _stateLabels;
            set { _stateLabels = value; OnPropertyChanged(nameof(StateLabels)); }
        }

        public MainViewModel()
        {
            _client = new ObservatoryClient();

            Observatories = new ObservableCollection<ObservatoryViewModel>();
            Observatories.CollectionChanged += (s, e) => UpdateChartCounts();

            // init commands
            RefreshCommand = new RelayCommand(_ => LoadObservatories());
            AddNewCommand = new RelayCommand(_ => AddNewObservatory());
            ViewDetailsCommand = new RelayCommand(vm => ViewDetails((ObservatoryViewModel)vm));
            DeleteCommand = new RelayCommand(id => ExecuteDeleteWithUndo((Guid)id));
            UpdateCommand = new RelayCommand(vm => UpdateObservatory((ObservatoryViewModel)vm));
            AdvanceStateCommand = new RelayCommand(id => AdvanceState((Guid)id));
            SearchCommand = new RelayCommand(_ => SearchObservatories());

            AddSatellite = new RelayCommand(param =>
            {
                if (param == null)
                {
                    ShowAddSatelliteDialog();
                    return;
                }

                if (param is Tuple<SatelliteObservationDto, SatelliteDto> tup)
                {
                    AddSatelliteObservationAndRefresh(tup.Item1, tup.Item2);
                    return;
                }

                if (param is object[] arr && arr.Length >= 2 &&
                    arr[0] is SatelliteObservationDto sObs && arr[1] is SatelliteDto sSat)
                {
                    AddSatelliteObservationAndRefresh(sObs, sSat);
                    LoadObservatories();
                    return;
                }

                MessageBox.Show("AddSatellite command expects (SatelliteObservationDto, SatelliteDto) as parameter.",
                                "Invalid parameter", MessageBoxButton.OK, MessageBoxImage.Warning);
            });

            // satellite commands
            ViewSatelliteCommand = new RelayCommand(obj => ViewSatellite(obj));
            EditSatelliteCommand = new RelayCommand(obj => EditSatellite(obj));
            DeleteSatelliteCommand = new RelayCommand(id => DeleteSatellite((Guid)id));

            _commandManager.StateChanged += () =>
            {
                OnPropertyChanged(nameof(CanUndo));
                OnPropertyChanged(nameof(CanRedo));
                System.Windows.Input.CommandManager.InvalidateRequerySuggested();
            };

            UndoCommand = new RelayCommand(_ => { _commandManager.Undo(); RefreshAfterCommand(); }, _ => _commandManager.CanUndo);
            RedoCommand = new RelayCommand(_ => { _commandManager.Redo(); RefreshAfterCommand(); }, _ => _commandManager.CanRedo);

            // initial load
            LoadObservatories();
        }

        // -------------------------
        // ShowAddSatelliteDialog (keeps previous behavior, then reload satellites)
        // -------------------------
        private void ShowAddSatelliteDialog()
        {
            var win = new AddSatelliteWindow
            {
                Owner = Application.Current.MainWindow
            };

            // populate combos (if lookups not loaded yet, try to load)
            if ((Telescopes == null || !Telescopes.Any()) || (Locations == null || !Locations.Any()))
            {
                try
                {
                    var teles = _client.GetAllTelescopes() ?? new List<TelescopeDto>();
                    var locs = _client.GetAllLocations() ?? new List<LocationDto>();
                    Telescopes = teles;
                    Locations = locs;
                }
                catch
                {
                    // ignore - allow user to create new telescope/location manually
                }
            }

            win.SetLookups(Telescopes, Locations);

            if (win.ShowDialog() != true) return;

            var satDto = win.SatelliteDto;
            if (satDto == null)
            {
                MessageBox.Show("No satellite data provided.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            try
            {
                // Use adapter: pass the same satDto as both observation and satellite (SatelliteDto inherits SatelliteObservationDto)
                var adapter = new Common.Adapter.SatelliteAdapter(satDto, satDto);
                var result = adapter.ToResult();

                // Determine telescope id (existing vs create)
                Guid telescopeId;
                if (win.UseExistingTelescope && win.SelectedTelescopeId != Guid.Empty)
                {
                    telescopeId = win.SelectedTelescopeId;
                }
                else
                {
                    var telToCreate = result.TelescopeToCreate ?? new TelescopeDto
                    {
                        TelescopeId = Guid.NewGuid(),
                        Label = !string.IsNullOrWhiteSpace(win.NewTelescopeLabel) ? win.NewTelescopeLabel : (result.TelescopeToCreate?.Label ?? $"Telescope {satDto.Designation}"),
                        Type = TelescopeType.REFLECTING,
                        Precision = double.TryParse(win.NewTelescopePrecision, NumberStyles.Float, CultureInfo.InvariantCulture, out var p) ? p : result.TelescopeToCreate?.Precision ?? 1.0,
                        Observatories = new List<Guid>()
                    };

                    TelescopeDto createdTel = null;
                    try
                    {
                        createdTel = _client.CreateTelescope(telToCreate);
                    }
                    catch
                    {
                        Telescopes = Telescopes ?? new List<TelescopeDto>();
                        Telescopes.Add(telToCreate);
                        createdTel = telToCreate;
                    }

                    telescopeId = createdTel.TelescopeId;
                    if (!Telescopes.Any(t => t.TelescopeId == telescopeId)) Telescopes.Add(createdTel);
                }

                // Determine location id (existing vs create)
                Guid locationId;
                if (win.UseExistingLocation && win.SelectedLocationId != Guid.Empty)
                {
                    locationId = win.SelectedLocationId;
                }
                else
                {
                    var locToCreate = result.LocationToCreate ?? new LocationDto
                    {
                        LocationId = Guid.NewGuid(),
                        Latitude = double.TryParse(win.NewLocationLat, NumberStyles.Float, CultureInfo.InvariantCulture, out var la) ? la : 0,
                        Longitude = double.TryParse(win.NewLocationLon, NumberStyles.Float, CultureInfo.InvariantCulture, out var lo) ? lo : 0,
                        Observatories = new List<Guid>()
                    };

                    LocationDto createdLoc = null;
                    try
                    {
                        createdLoc = _client.CreateLocation(locToCreate);
                    }
                    catch
                    {
                        Locations = Locations ?? new List<LocationDto>();
                        Locations.Add(locToCreate);
                        createdLoc = locToCreate;
                    }

                    locationId = createdLoc.LocationId;
                    if (!Locations.Any(l => l.LocationId == locationId)) Locations.Add(createdLoc);
                }

                // Create observatory using adapter-provided observatory, but override chosen telescope/location ids
                var obsToCreate = result.Observatory ?? new ObservatoryDto
                {
                    Id = Guid.NewGuid(),
                    Name = $"Satellite {satDto.Designation}",
                    ObservedObject = satDto.Target ?? "(unknown)",
                    ObservationDate = satDto.Timestamp != default ? satDto.Timestamp : DateTime.UtcNow,
                    State = ObservatoryState.ACTIVE
                };

                obsToCreate.TelescopeId = telescopeId;
                obsToCreate.LocationId = locationId;

                // Use command wrapper so observatory creation goes into undo stack
                ExecuteCreateWithUndo(obsToCreate);

                // finally refresh UI/lookups
                LoadObservatories();

                // Ensure satellites list updated as well (try reflection-based loader)
                TryLoadSatellites();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to add satellite observation: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // -------------------------
        // Load / Refresh
        // -------------------------
        public void LoadObservatories()
        {
            var obsList = _client.GetAll();
            var teles = _client.GetAllTelescopes();
            var locs = _client.GetAllLocations();

            Telescopes = teles ?? new List<TelescopeDto>();
            Locations = locs ?? new List<LocationDto>();

            _telById = Telescopes.ToDictionary(t => t.TelescopeId, t => t.Label);
            _locById = Locations.ToDictionary(l => l.LocationId, l => $"{l.Latitude}, {l.Longitude}");

            Observatories.Clear();
            foreach (var o in obsList ?? Enumerable.Empty<ObservatoryDto>())
            {
                Observatories.Add(MapToViewModel(o));
            }

            // try to load satellites (reflection safe)
            TryLoadSatellites();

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

        // -------------------------
        // Reflection-based satellite loader (safe if client has GetAllSatellites)
        // -------------------------
        private void TryLoadSatellites()
        {
            Satellites.Clear();

            try
            {
                var m = _client.GetType().GetMethod("GetAllSatellites", BindingFlags.Instance | BindingFlags.Public | BindingFlags.IgnoreCase);
                if (m != null)
                {
                    var result = m.Invoke(_client, null);
                    if (result is IEnumerable<SatelliteDto> typed)
                    {
                        foreach (var s in typed) Satellites.Add(s);
                        return;
                    }

                    if (result is IEnumerable en)
                    {
                        foreach (var item in en)
                        {
                            if (item is SatelliteDto sd) Satellites.Add(sd);
                            // if server returns a different DTO shape, adapt here
                        }

                        if (Satellites.Count > 0) return;
                    }
                }

                // fallback strategy: try to extract satellite-like items from observatories (if you adapted them into observatory DTOs)
                // Example: if Observatories contain a property or related satellite info, adapt here.
                // (Left intentionally empty — implement if your observatory DTO contains satellite info.)
            }
            catch
            {
                // ignore reflection/runtime errors — satellites will remain empty
            }
        }

        // -------------------------
        // Add / Edit Observatories
        // -------------------------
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

                ExecuteCreateWithUndo(edited);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Create failed: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }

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

            var beforeDto = CloneDto(vm.Dto);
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

            var updated = editVm.EditedObservatory;

            var cmd = new UpdateObservatoryCommand(
                _client,
                beforeDto,
                updated,
                res =>
                {
                    var idx = Observatories.ToList().FindIndex(v => v.Id == res.Id);
                    if (idx >= 0) Observatories[idx] = MapToViewModel(res);
                    else LoadObservatories();
                    UpdateChartCounts();
                },
                res =>
                {
                    var idx = Observatories.ToList().FindIndex(v => v.Id == res.Id);
                    if (idx >= 0) Observatories[idx] = MapToViewModel(res);
                    else LoadObservatories();
                    UpdateChartCounts();
                });

            _commandManager.ExecuteCommand(cmd);
        }

        // -------------------------
        // Delete / Advance / Search
        // -------------------------
        private void DeleteObservatory(Guid id)
        {
            _client.Delete(id);
            LoadObservatories();
        }

        private void AdvanceState(Guid id)
        {
            var cmd = new ViewModel.Commands.AdvanceStateCommand(
                id,
                _client,
                applyResult: updated =>
                {
                    if (updated == null)
                    {
                        LoadObservatories();
                        return;
                    }

                    var idx = Observatories.ToList().FindIndex(v => v.Id == updated.Id);
                    if (idx >= 0)
                    {
                        RefreshLookupsIfNeeded(updated);
                        Observatories[idx] = MapToViewModel(updated);
                    }
                    else
                    {
                        LoadObservatories();
                    }

                    UpdateChartCounts();
                },
                applyUndo: restored =>
                {
                    if (restored == null)
                    {
                        LoadObservatories();
                        return;
                    }

                    var idx = Observatories.ToList().FindIndex(v => v.Id == restored.Id);
                    if (idx >= 0)
                    {
                        RefreshLookupsIfNeeded(restored);
                        Observatories[idx] = MapToViewModel(restored);
                    }
                    else
                    {
                        LoadObservatories();
                    }

                    UpdateChartCounts();
                }
            );

            _commandManager.ExecuteCommand(cmd);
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

            foreach (var obs in all ?? Enumerable.Empty<ObservatoryDto>())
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

        // -------------------------
        // Chart update helper
        // -------------------------
        private void UpdateChartCounts()
        {
            var states = Enum.GetValues(typeof(ObservatoryState)).Cast<ObservatoryState>().ToArray();
            var counts = states.Select(s => (double)Observatories.Count(o => o.State == s)).ToArray();

            StateLabels = states.Select(s => s.ToString()).ToArray();

            Series = new ISeries[]
            {
                new ColumnSeries<double>
                {
                    Name = "Observatories by state",
                    Values = counts
                }
            };

            XAxes = new Axis[]
            {
                new Axis
                {
                    Labels = StateLabels,
                    LabelsRotation = 10
                }
            };

            var max = (counts.Length > 0) ? counts.Max() : 1;
            YAxes = new Axis[]
            {
                new Axis
                {
                    MinLimit = 0,
                    MaxLimit = Math.Max(max, 1) + 1,
                    MinStep = 1
                }
            };
        }

        // -------------------------
        // Satellite helpers & commands
        // -------------------------
        private void ViewSatellite(object param)
        {
            if (param is SatelliteDto s)
            {
                MessageBox.Show($"Satellite: {s.Designation}\nPosition: {s.Position}\nAltitude: {s.Altitude}\nTarget: {s.Target}\nTimestamp: {s.Timestamp}",
                                "Satellite details", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void EditSatellite(object param)
        {
            if (param is SatelliteDto s)
            {
                // placeholder - implement EditSatelliteWindow when desired
                MessageBox.Show($"Edit satellite not implemented yet. Designation: {s.Designation}", "Edit", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void DeleteSatellite(Guid id)
        {
            // attempt local removal; server delete not invoked here (client may not expose it)
            var item = Satellites.FirstOrDefault(x => x.SatelliteId == id);
            if (item != null) Satellites.Remove(item);
        }

        // -------------------------
        // Compatibility: add observation + satellite
        // -------------------------
        public void AddSatelliteObservationAndRefresh(SatelliteObservationDto obs, SatelliteDto sat)
        {
            try
            {
                _client.AddSatelliteObservation(obs, sat);
                LoadObservatories();
                TryLoadSatellites();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to add satellite observation: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // -------------------------
        // Undo / Redo helpers & commands execution wrappers
        // -------------------------
        private void RefreshAfterCommand()
        {
            OnPropertyChanged(nameof(Series));
            OnPropertyChanged(nameof(XAxes));
            OnPropertyChanged(nameof(YAxes));
            OnPropertyChanged(nameof(StateLabels));
        }

        public void ExecuteDeleteWithUndo(Guid id)
        {
            var vm = Observatories.FirstOrDefault(o => o.Id == id);
            if (vm == null) return;
            var backup = CloneDto(vm.Dto);

            var cmd = new DeleteObservatoryCommand(
                _client,
                id,
                backup,
                removeId =>
                {
                    var item = Observatories.FirstOrDefault(x => x.Id == removeId);
                    if (item != null) Observatories.Remove(item);
                    UpdateChartCounts();
                },
                recreated =>
                {
                    Observatories.Add(MapToViewModel(recreated));
                    UpdateChartCounts();
                });

            _commandManager.ExecuteCommand(cmd);
        }

        public void ExecuteUpdateWithUndo(ObservatoryDto original, ObservatoryDto updated)
        {
            var beforeCopy = CloneDto(original);

            var cmd = new UpdateObservatoryCommand(
                _client,
                beforeCopy,
                updated,
                res =>
                {
                    var idx = Observatories.ToList().FindIndex(v => v.Id == res.Id);
                    if (idx >= 0) Observatories[idx] = MapToViewModel(res);
                    else LoadObservatories();
                    UpdateChartCounts();
                },
                res =>
                {
                    var idx = Observatories.ToList().FindIndex(v => v.Id == res.Id);
                    if (idx >= 0) Observatories[idx] = MapToViewModel(res);
                    else LoadObservatories();
                    UpdateChartCounts();
                });

            _commandManager.ExecuteCommand(cmd);
        }

        public void ExecuteCreateWithUndo(ObservatoryDto toCreate)
        {
            var cmd = new CreateObservatoryCommand(
                _client,
                toCreate,
                created =>
                {
                    Observatories.Add(MapToViewModel(created));
                    UpdateChartCounts();
                },
                id =>
                {
                    var item = Observatories.FirstOrDefault(x => x.Id == id);
                    if (item != null) Observatories.Remove(item);
                    UpdateChartCounts();
                });

            _commandManager.ExecuteCommand(cmd);
        }

        // -------------------------
        // Helpers
        // -------------------------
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

        // -------------------------
        // INotifyPropertyChanged
        // -------------------------
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
