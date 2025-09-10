using Common.Dtos;
using Common.Enums;
using System.Collections;
using System.Collections.Concurrent;
using System.ComponentModel;
using System.Globalization;

namespace Client.ViewModel.Helper
{
    public class EditObservatoryViewModel : INotifyPropertyChanged, INotifyDataErrorInfo
    {
        private readonly ObservatoryDto _dto;

        public EditObservatoryViewModel(ObservatoryDto dto, string mode = "Edit", bool isReadOnly = false)
        {
            _dto = dto ?? throw new ArgumentNullException(nameof(dto));
            Mode = mode;
            IsReadOnly = isReadOnly;
        }

        public string Mode { get; }
        public string WindowTitle =>
            Mode == "Info" ? "Observatory - Info" :
            Mode == "Create" ? "Create new Observatory" :
            Mode == "Edit" ? "Edit Observatory" : "Observatory";

        public bool IsReadOnly { get; }

        public Action<ObservatoryDto> OnSaved { get; set; }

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
                    ValidateProperty(nameof(Name));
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
                    ValidateProperty(nameof(ObservedObject));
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
                    ValidateProperty(nameof(ObservationDate));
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
                    ValidateProperty(nameof(State));
                }
            }
        }

        public Guid TelescopeId
        {
            get => _dto.TelescopeId;
            set
            {
                if (_dto.TelescopeId != value)
                {
                    _dto.TelescopeId = value;
                    OnPropertyChanged(nameof(TelescopeId));
                    ValidateProperty(nameof(TelescopeId));
                    OnPropertyChanged(nameof(SelectedTelescope));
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
                    ValidateProperty(nameof(LocationId));
                    OnPropertyChanged(nameof(SelectedLocation));
                }
            }
        }

        private IEnumerable<TelescopeDto> _allTelescopes = Enumerable.Empty<TelescopeDto>();
        public IEnumerable<TelescopeDto> AllTelescopes
        {
            get => _allTelescopes;
            set
            {
                _allTelescopes = value ?? Enumerable.Empty<TelescopeDto>();
                OnPropertyChanged(nameof(AllTelescopes));
                OnPropertyChanged(nameof(SelectedTelescope));

                ValidateProperty(nameof(TelescopeId));
                ValidateProperty(nameof(UseExistingTelescope));
                ValidateProperty(nameof(NewTelescopeLabel));
                ValidateProperty(nameof(NewTelescopePrecision));
            }
        }

        private IEnumerable<LocationDto> _allLocations = Enumerable.Empty<LocationDto>();
        public IEnumerable<LocationDto> AllLocations
        {
            get => _allLocations;
            set
            {
                _allLocations = value ?? Enumerable.Empty<LocationDto>();
                OnPropertyChanged(nameof(AllLocations));
                OnPropertyChanged(nameof(SelectedLocation));

                ValidateProperty(nameof(LocationId));
                ValidateProperty(nameof(UseExistingLocation));
                ValidateProperty(nameof(NewLocationLatitude));
                ValidateProperty(nameof(NewLocationLongitude));
            }
        }

        public IEnumerable<TelescopeType> TelescopeTypes => Enum.GetValues(typeof(TelescopeType)).Cast<TelescopeType>();
        public IEnumerable<ObservatoryState> ObservatoryStates => Enum.GetValues(typeof(ObservatoryState)).Cast<ObservatoryState>();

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
                    ValidateProperty(nameof(TelescopeId));
                    ValidateProperty(nameof(NewTelescopeLabel));
                    ValidateProperty(nameof(NewTelescopePrecision));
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
                    ValidateProperty(nameof(NewTelescopeLabel));
                    ValidateProperty(nameof(UseExistingTelescope));
                    ValidateProperty(nameof(TelescopeId));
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
                    ValidateProperty(nameof(NewTelescopePrecision));
                    ValidateProperty(nameof(UseExistingTelescope));
                    ValidateProperty(nameof(TelescopeId));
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
                    ValidateProperty(nameof(LocationId));
                    ValidateProperty(nameof(NewLocationLatitude));
                    ValidateProperty(nameof(NewLocationLongitude));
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
                    ValidateProperty(nameof(NewLocationLatitude));
                    ValidateProperty(nameof(UseExistingLocation));
                    ValidateProperty(nameof(LocationId));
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
                    ValidateProperty(nameof(NewLocationLongitude));
                    ValidateProperty(nameof(UseExistingLocation));
                    ValidateProperty(nameof(LocationId));
                }
            }
        }

        // convenience selected objects
        public TelescopeDto SelectedTelescope => AllTelescopes.FirstOrDefault(t => t.TelescopeId == TelescopeId);
        public LocationDto SelectedLocation => AllLocations.FirstOrDefault(l => l.LocationId == LocationId);

        // -------------------------
        // INotifyDataErrorInfo implementation
        // -------------------------
        private readonly ConcurrentDictionary<string, List<string>> _errors = new ConcurrentDictionary<string, List<string>>();

        public bool HasErrors => _errors.Any(kvp => kvp.Value?.Count > 0);

        public event EventHandler<DataErrorsChangedEventArgs> ErrorsChanged;

        protected void RaiseErrorsChanged(string propertyName)
        {
            ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(propertyName));
            OnPropertyChanged(nameof(HasErrors));
        }

        public IEnumerable GetErrors(string propertyName)
        {
            if (string.IsNullOrEmpty(propertyName))
                return _errors.SelectMany(kvp => kvp.Value).ToList();

            if (_errors.TryGetValue(propertyName, out var list))
                return list;
            return null;
        }

        // Validate single property
        public void ValidateProperty(string propertyName)
        {
            if (string.IsNullOrEmpty(propertyName)) return;

            // remove previous errors for this specific key
            _errors.TryRemove(propertyName, out _);

            var errors = new List<string>();

            switch (propertyName)
            {
                case nameof(Name):
                    if (string.IsNullOrWhiteSpace(Name)) errors.Add("Name is required.");
                    break;

                case nameof(ObservedObject):
                    if (string.IsNullOrWhiteSpace(ObservedObject)) errors.Add("Observed object is required.");
                    break;

                case nameof(ObservationDate):
                    if (ObservationDate == null || ObservationDate == DateTime.MinValue)
                        errors.Add("Observation date must be set.");
                    break;

                case nameof(TelescopeId):
                    // If using existing telescope -> ensure TelescopeId set
                    if (UseExistingTelescope)
                    {
                        if (TelescopeId == Guid.Empty)
                            errors.Add("Select an existing telescope.");
                    }
                    break;

                case nameof(UseExistingTelescope):
                    // If we are in "create new" mode there are no errors here; otherwise ensure existing id present
                    if (UseExistingTelescope)
                    {
                        if (TelescopeId == Guid.Empty)
                            errors.Add("Select an existing telescope.");
                    }
                    else
                    {
                        // in create-new mode we require label + precision; attach errors to the specific properties below too
                        if (string.IsNullOrWhiteSpace(NewTelescopeLabel))
                            errors.Add("New telescope label is required.");
                        if (!double.TryParse(NewTelescopePrecision, NumberStyles.Float, CultureInfo.InvariantCulture, out var p))
                            errors.Add("Precision must be a number.");
                        else if (p < 0)
                            errors.Add("Precision must be non-negative.");
                    }
                    break;

                case nameof(NewTelescopeLabel):
                    if (!UseExistingTelescope)
                    {
                        if (string.IsNullOrWhiteSpace(NewTelescopeLabel))
                            errors.Add("New telescope label is required.");
                    }
                    break;

                case nameof(NewTelescopePrecision):
                    if (!UseExistingTelescope)
                    {
                        if (!double.TryParse(NewTelescopePrecision, NumberStyles.Float, CultureInfo.InvariantCulture, out var p))
                            errors.Add("Precision must be a number.");
                        else if (p < 0)
                            errors.Add("Precision must be non-negative.");
                    }
                    break;

                case nameof(LocationId):
                    if (UseExistingLocation)
                    {
                        if (LocationId == Guid.Empty)
                            errors.Add("Select an existing location.");
                    }
                    break;

                case nameof(UseExistingLocation):
                    if (UseExistingLocation)
                    {
                        if (LocationId == Guid.Empty)
                            errors.Add("Select an existing location.");
                    }
                    else
                    {
                        if (!double.TryParse(NewLocationLatitude, NumberStyles.Float, CultureInfo.InvariantCulture, out var lat))
                            errors.Add("Latitude must be a number.");
                        else if (lat < -90 || lat > 90)
                            errors.Add("Latitude must be between -90 and 90.");

                        if (!double.TryParse(NewLocationLongitude, NumberStyles.Float, CultureInfo.InvariantCulture, out var lng))
                            errors.Add("Longitude must be a number.");
                        else if (lng < -180 || lng > 180)
                            errors.Add("Longitude must be between -180 and 180.");
                    }
                    break;

                case nameof(NewLocationLatitude):
                    if (!UseExistingLocation)
                    {
                        if (!double.TryParse(NewLocationLatitude, NumberStyles.Float, CultureInfo.InvariantCulture, out var lat))
                            errors.Add("Latitude must be a number.");
                        else if (lat < -90 || lat > 90)
                            errors.Add("Latitude must be between -90 and 90.");
                    }
                    break;

                case nameof(NewLocationLongitude):
                    if (!UseExistingLocation)
                    {
                        if (!double.TryParse(NewLocationLongitude, NumberStyles.Float, CultureInfo.InvariantCulture, out var lng))
                            errors.Add("Longitude must be a number.");
                        else if (lng < -180 || lng > 180)
                            errors.Add("Longitude must be between -180 and 180.");
                    }
                    break;
            }

            if (errors.Any())
            {
                _errors[propertyName] = errors;
                RaiseErrorsChanged(propertyName);
            }
            else
            {
                // remove if exists
                _errors.TryRemove(propertyName, out _);
                RaiseErrorsChanged(propertyName);
            }

            if (propertyName == nameof(UseExistingLocation) || propertyName == nameof(LocationId) ||
                propertyName == nameof(NewLocationLatitude) || propertyName == nameof(NewLocationLongitude))
            {
                RaiseErrorsChanged(nameof(LocationId));
                RaiseErrorsChanged(nameof(NewLocationLatitude));
                RaiseErrorsChanged(nameof(NewLocationLongitude));
            }

            if (propertyName == nameof(UseExistingTelescope) || propertyName == nameof(TelescopeId) ||
                propertyName == nameof(NewTelescopeLabel) || propertyName == nameof(NewTelescopePrecision))
            {
                RaiseErrorsChanged(nameof(TelescopeId));
                RaiseErrorsChanged(nameof(NewTelescopeLabel));
                RaiseErrorsChanged(nameof(NewTelescopePrecision));
            }
        }

        // Validate everything (useful before final save)
        public void ValidateAll()
        {
            var props = new[]
            {
                nameof(Name),
                nameof(ObservedObject),
                nameof(ObservationDate),
                nameof(UseExistingTelescope),
                nameof(TelescopeId),
                nameof(NewTelescopeLabel),
                nameof(NewTelescopePrecision),
                nameof(UseExistingLocation),
                nameof(LocationId),
                nameof(NewLocationLatitude),
                nameof(NewLocationLongitude)
            };

            foreach (var p in props) ValidateProperty(p);
        }

        // -------------------------
        // INotifyPropertyChanged
        // -------------------------
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
