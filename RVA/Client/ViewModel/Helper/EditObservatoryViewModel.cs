using Common.Dtos;
using Common.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace Client.ViewModel.Helper
{
    public class EditObservatoryViewModel : INotifyPropertyChanged
    {
        private readonly ObservatoryDto _dto;

        public EditObservatoryViewModel(ObservatoryDto dto, bool isReadOnly = false)
        {
            _dto = dto ?? throw new ArgumentNullException(nameof(dto));
            IsReadOnly = isReadOnly;
        }

        public bool IsReadOnly { get; }

        public TelescopeDto? SelectedTelescope =>
            AllTelescopes.FirstOrDefault(t => t.TelescopeId == TelescopeId);

        public LocationDto? SelectedLocation =>
            AllLocations.FirstOrDefault(l => l.LocationId == LocationId);

        public ObservatoryDto EditedObservatory => _dto;

        public string Name
        {
            get => _dto.Name;
            set
            {
                if (_dto.Name != value)
                {
                    _dto.Name = value;
                    OnPropertyChanged(nameof(Name));
                }
            }
        }

        public string ObservedObject
        {
            get => _dto.ObservedObject;
            set
            {
                if (_dto.ObservedObject != value)
                {
                    _dto.ObservedObject = value;
                    OnPropertyChanged(nameof(ObservedObject));
                }
            }
        }

        public DateTime? ObservationDate
        {
            get => _dto.ObservationDate;
            set
            {
                var newVal = value ?? DateTime.MinValue;
                if (_dto.ObservationDate != newVal)
                {
                    _dto.ObservationDate = newVal;
                    OnPropertyChanged(nameof(ObservationDate));
                }
            }
        }

        public ObservatoryState State
        {
            get => _dto.State;
            set
            {
                if (_dto.State != value)
                {
                    _dto.State = value;
                    OnPropertyChanged(nameof(State));
                }
            }
        }

        // ---- New properties for Telescope and Location selection ----

        public Guid TelescopeId
        {
            get => _dto.TelescopeId;
            set
            {
                if (_dto.TelescopeId != value)
                {
                    _dto.TelescopeId = value;
                    OnPropertyChanged(nameof(TelescopeId));
                }
            }
        }

        public Guid LocationId
        {
            get => _dto.LocationId;
            set
            {
                if (_dto.LocationId != value)
                {
                    _dto.LocationId = value;
                    OnPropertyChanged(nameof(LocationId));
                }
            }
        }

        // Collections for ComboBoxes (set externally from MainViewModel)
        private IEnumerable<TelescopeDto> _allTelescopes = Enumerable.Empty<TelescopeDto>();
        public IEnumerable<TelescopeDto> AllTelescopes
        {
            get => _allTelescopes;
            set
            {
                if (_allTelescopes != value)
                {
                    _allTelescopes = value ?? Enumerable.Empty<TelescopeDto>();
                    OnPropertyChanged(nameof(AllTelescopes));
                }
            }
        }

        private IEnumerable<LocationDto> _allLocations = Enumerable.Empty<LocationDto>();
        public IEnumerable<LocationDto> AllLocations
        {
            get => _allLocations;
            set
            {
                if (_allLocations != value)
                {
                    _allLocations = value ?? Enumerable.Empty<LocationDto>();
                    OnPropertyChanged(nameof(AllLocations));
                }
            }
        }

        // For enum ComboBoxes
        public IEnumerable<TelescopeType> TelescopeTypes => Enum.GetValues(typeof(TelescopeType)).Cast<TelescopeType>();
        public IEnumerable<ObservatoryState> ObservatoryStates => Enum.GetValues(typeof(ObservatoryState)).Cast<ObservatoryState>();

        // ---- Create-new fields & bindings ----

        private bool _useExistingTelescope = true;
        public bool UseExistingTelescope
        {
            get => _useExistingTelescope;
            set
            {
                if (_useExistingTelescope != value)
                {
                    _useExistingTelescope = value;
                    OnPropertyChanged(nameof(UseExistingTelescope));
                }
            }
        }

        private string _newTelescopeLabel = string.Empty;
        public string NewTelescopeLabel
        {
            get => _newTelescopeLabel;
            set
            {
                if (_newTelescopeLabel != value)
                {
                    _newTelescopeLabel = value;
                    OnPropertyChanged(nameof(NewTelescopeLabel));
                }
            }
        }

        private TelescopeType _newTelescopeType = TelescopeType.REFLECTING;
        public TelescopeType NewTelescopeType
        {
            get => _newTelescopeType;
            set
            {
                if (!EqualityComparer<TelescopeType>.Default.Equals(_newTelescopeType, value))
                {
                    _newTelescopeType = value;
                    OnPropertyChanged(nameof(NewTelescopeType));
                }
            }
        }

        // New precision string (bound to TextBox). Parsed by caller when creating DTO.
        private string _newTelescopePrecision = "0.0";
        public string NewTelescopePrecision
        {
            get => _newTelescopePrecision;
            set
            {
                if (_newTelescopePrecision != value)
                {
                    _newTelescopePrecision = value;
                    OnPropertyChanged(nameof(NewTelescopePrecision));
                }
            }
        }

        private bool _useExistingLocation = true;
        public bool UseExistingLocation
        {
            get => _useExistingLocation;
            set
            {
                if (_useExistingLocation != value)
                {
                    _useExistingLocation = value;
                    OnPropertyChanged(nameof(UseExistingLocation));
                }
            }
        }

        private string _newLocationDisplay = string.Empty;
        public string NewLocationDisplay
        {
            get => _newLocationDisplay;
            set
            {
                if (_newLocationDisplay != value)
                {
                    _newLocationDisplay = value;
                    OnPropertyChanged(nameof(NewLocationDisplay));
                }
            }
        }

        private string _newLocationLatitude = string.Empty;
        public string NewLocationLatitude
        {
            get => _newLocationLatitude;
            set
            {
                if (_newLocationLatitude != value)
                {
                    _newLocationLatitude = value;
                    OnPropertyChanged(nameof(NewLocationLatitude));
                }
            }
        }

        private string _newLocationLongitude = string.Empty;
        public string NewLocationLongitude
        {
            get => _newLocationLongitude;
            set
            {
                if (_newLocationLongitude != value)
                {
                    _newLocationLongitude = value;
                    OnPropertyChanged(nameof(NewLocationLongitude));
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        private readonly string _mode;
        public string WindowTitle => _mode switch
        {
            "Info" => "Observatory Information",
            "Edit" => "Edit Observatory",
            "Create" => "Create New Observatory",
            _ => "Observatory"
        };

        public EditObservatoryViewModel(ObservatoryDto dto, string mode, bool isReadOnly = false)
        {
            _dto = dto ?? throw new ArgumentNullException(nameof(dto));
            _mode = mode;
            IsReadOnly = isReadOnly;
        }

    }
}
