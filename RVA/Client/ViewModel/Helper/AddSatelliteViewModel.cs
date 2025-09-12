using Common.Dtos;
using Common.Enums;
using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;

namespace Client.ViewModels
{
    public class AddSatelliteViewModel : INotifyPropertyChanged, INotifyDataErrorInfo
    {
        // backing fields
        private string _designation = string.Empty;
        private string _altitudeText = "0";
        private string _target = string.Empty;
        private DateTime? _timestamp;
        private bool _useExistingTelescope = true;
        private Guid _selectedTelescopeId = Guid.Empty;
        private string _newTelescopeLabel = string.Empty;
        private TelescopeType _newTelescopeType = TelescopeType.REFLECTING;
        private string _newTelescopePrecision = "0.0";
        private bool _useExistingLocation = true;
        private Guid _selectedLocationId = Guid.Empty;
        private string _newLocationLatitude = string.Empty;
        private string _newLocationLongitude = string.Empty;

        // errors store
        private readonly ConcurrentDictionary<string, List<string>> _errors = new ConcurrentDictionary<string, List<string>>();

        // lookups
        public IEnumerable<TelescopeDto> Telescopes { get; private set; } = Enumerable.Empty<TelescopeDto>();
        public IEnumerable<LocationDto> Locations { get; private set; } = Enumerable.Empty<LocationDto>();

        // properties bound from XAML
        public string Designation
        {
            get => _designation;
            set
            {
                if (_designation != value)
                {
                    _designation = value;
                    OnPropertyChanged(nameof(Designation));
                    ValidateProperty(nameof(Designation));
                }
            }
        }

        public string Position => ComputePositionString();

        public string AltitudeText
        {
            get => _altitudeText;
            set
            {
                if (_altitudeText != value)
                {
                    _altitudeText = value;
                    OnPropertyChanged(nameof(AltitudeText));
                    ValidateProperty(nameof(AltitudeText));
                }
            }
        }

        public string Target
        {
            get => _target;
            set
            {
                if (_target != value)
                {
                    _target = value;
                    OnPropertyChanged(nameof(Target));
                    ValidateProperty(nameof(Target));
                }
            }
        }

        public DateTime? Timestamp
        {
            get => _timestamp;
            set
            {
                if (_timestamp != value)
                {
                    _timestamp = value;
                    OnPropertyChanged(nameof(Timestamp));
                    ValidateProperty(nameof(Timestamp));
                }
            }
        }

        // Telescope selection / create
        public bool UseExistingTelescope
        {
            get => _useExistingTelescope;
            set
            {
                if (_useExistingTelescope != value)
                {
                    _useExistingTelescope = value;
                    OnPropertyChanged(nameof(UseExistingTelescope));
                    OnPropertyChanged(nameof(IsCreatingTelescope));

                    // validate dependent properties immediately so UI updates (red borders etc)
                    ValidateProperty(nameof(SelectedTelescopeId));
                    ValidateProperty(nameof(NewTelescopeLabel));
                    ValidateProperty(nameof(NewTelescopePrecision));

                    // HasErrors might have changed
                    OnPropertyChanged(nameof(HasErrors));
                }
            }
        }

        public bool IsCreatingTelescope => !UseExistingTelescope;

        public Guid SelectedTelescopeId
        {
            get => _selectedTelescopeId;
            set
            {
                if (_selectedTelescopeId != value)
                {
                    _selectedTelescopeId = value;
                    OnPropertyChanged(nameof(SelectedTelescopeId));
                    OnPropertyChanged(nameof(Position));
                    ValidateProperty(nameof(SelectedTelescopeId));
                    OnPropertyChanged(nameof(HasErrors));
                }
            }
        }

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
                    OnPropertyChanged(nameof(HasErrors));
                }
            }
        }

        public TelescopeType NewTelescopeType
        {
            get => _newTelescopeType;
            set
            {
                if (_newTelescopeType != value)
                {
                    _newTelescopeType = value;
                    OnPropertyChanged(nameof(NewTelescopeType));
                }
            }
        }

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
                    OnPropertyChanged(nameof(HasErrors));
                }
            }
        }

        // Location selection / create
        public bool UseExistingLocation
        {
            get => _useExistingLocation;
            set
            {
                if (_useExistingLocation != value)
                {
                    _useExistingLocation = value;
                    OnPropertyChanged(nameof(UseExistingLocation));
                    OnPropertyChanged(nameof(IsCreatingLocation));

                    // validate dependent properties immediately so UI updates (red borders etc)
                    ValidateProperty(nameof(SelectedLocationId));
                    ValidateProperty(nameof(NewLocationLatitude));
                    ValidateProperty(nameof(NewLocationLongitude));

                    UpdatePosition();
                    OnPropertyChanged(nameof(HasErrors));
                }
            }
        }

        public bool IsCreatingLocation => !UseExistingLocation;

        public Guid SelectedLocationId
        {
            get => _selectedLocationId;
            set
            {
                if (_selectedLocationId != value)
                {
                    _selectedLocationId = value;
                    OnPropertyChanged(nameof(SelectedLocationId));
                    UpdatePosition();
                    ValidateProperty(nameof(SelectedLocationId));
                    OnPropertyChanged(nameof(HasErrors));
                }
            }
        }

        public string NewLocationLatitude
        {
            get => _newLocationLatitude;
            set
            {
                if (_newLocationLatitude != value)
                {
                    _newLocationLatitude = value;
                    OnPropertyChanged(nameof(NewLocationLatitude));
                    UpdatePosition();
                    ValidateProperty(nameof(NewLocationLatitude));
                    OnPropertyChanged(nameof(HasErrors));
                }
            }
        }

        public string NewLocationLongitude
        {
            get => _newLocationLongitude;
            set
            {
                if (_newLocationLongitude != value)
                {
                    _newLocationLongitude = value;
                    OnPropertyChanged(nameof(NewLocationLongitude));
                    UpdatePosition();
                    ValidateProperty(nameof(NewLocationLongitude));
                    OnPropertyChanged(nameof(HasErrors));
                }
            }
        }

        // expose enum list for ComboBox
        public IEnumerable<TelescopeType> TelescopeTypes => Enum.GetValues(typeof(TelescopeType)).Cast<TelescopeType>();

        public AddSatelliteViewModel()
        {
            Timestamp = DateTime.Now;
        }

        public void SetLookups(IEnumerable<TelescopeDto> telescopes, IEnumerable<LocationDto> locations)
        {
            Telescopes = (telescopes ?? Enumerable.Empty<TelescopeDto>()).ToList();
            Locations = (locations ?? Enumerable.Empty<LocationDto>()).ToList();

            if (Telescopes.Any() && SelectedTelescopeId == Guid.Empty) SelectedTelescopeId = Telescopes.First().TelescopeId;
            if (Locations.Any() && SelectedLocationId == Guid.Empty) SelectedLocationId = Locations.First().LocationId;

            OnPropertyChanged(nameof(Telescopes));
            OnPropertyChanged(nameof(Locations));
            UpdatePosition();

            // run validation for defaults
            ValidateAll();
        }

        private string ComputePositionString()
        {
            if (UseExistingLocation)
            {
                var loc = Locations.FirstOrDefault(l => l.LocationId == SelectedLocationId);
                if (loc != null)
                    return $"{loc.Latitude.ToString("G", CultureInfo.InvariantCulture)},{loc.Longitude.ToString("G", CultureInfo.InvariantCulture)}";
                return string.Empty;
            }
            else
            {
                if (double.TryParse(NewLocationLatitude, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out var la) &&
                    double.TryParse(NewLocationLongitude, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out var lo))
                {
                    return $"{la.ToString("G", CultureInfo.InvariantCulture)},{lo.ToString("G", CultureInfo.InvariantCulture)}";
                }
                if (double.TryParse(NewLocationLatitude, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out var la2))
                    return $"{la2.ToString("G", CultureInfo.InvariantCulture)},";
                if (double.TryParse(NewLocationLongitude, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out var lo2))
                    return $",{lo2.ToString("G", CultureInfo.InvariantCulture)}";
                return string.Empty;
            }
        }

        private void UpdatePosition()
        {
            OnPropertyChanged(nameof(Position));
        }

        // INotifyDataErrorInfo implementation
        public bool HasErrors => _errors.Any(kv => kv.Value?.Count > 0);

        public event EventHandler<DataErrorsChangedEventArgs> ErrorsChanged;

        public IEnumerable GetErrors(string propertyName)
        {
            if (string.IsNullOrEmpty(propertyName))
                return _errors.SelectMany(kv => kv.Value).ToList();
            if (_errors.TryGetValue(propertyName, out var list))
                return list;
            return Enumerable.Empty<string>();
        }

        private void AddError(string propertyName, string error)
        {
            if (!_errors.TryGetValue(propertyName, out var list))
            {
                list = new List<string>();
                _errors[propertyName] = list;
            }
            if (!list.Contains(error))
            {
                list.Add(error);
                ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(propertyName));
                OnPropertyChanged(nameof(HasErrors));
            }
        }

        private void ClearErrors(string propertyName)
        {
            if (_errors.TryRemove(propertyName, out _))
            {
                ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(propertyName));
                OnPropertyChanged(nameof(HasErrors));
            }
        }

        // Validate a single property (called from setters)
        private void ValidateProperty(string propertyName)
        {
            // clear previous
            ClearErrors(propertyName);

            switch (propertyName)
            {
                case nameof(Designation):
                    if (string.IsNullOrWhiteSpace(Designation))
                        AddError(propertyName, "Designation is required.");
                    break;

                case nameof(AltitudeText):
                    if (!double.TryParse(AltitudeText, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out var alt))
                        AddError(propertyName, "Altitude must be a number.");
                    break;

                case nameof(Target):
                    if (string.IsNullOrWhiteSpace(Target))
                        AddError(propertyName, "Target is required.");
                    break;

                case nameof(Timestamp):
                    if (Timestamp == null)
                        AddError(propertyName, "Timestamp is required.");
                    break;

                case nameof(SelectedTelescopeId):
                case nameof(UseExistingTelescope):
                    if (UseExistingTelescope)
                    {
                        if (SelectedTelescopeId == Guid.Empty)
                            AddError(nameof(SelectedTelescopeId), "Select an existing telescope.");
                    }
                    break;

                case nameof(NewTelescopeLabel):
                case nameof(NewTelescopePrecision):
                    if (!UseExistingTelescope)
                    {
                        if (string.IsNullOrWhiteSpace(NewTelescopeLabel))
                            AddError(nameof(NewTelescopeLabel), "New telescope label is required.");

                        if (!double.TryParse(NewTelescopePrecision, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out var prec))
                            AddError(nameof(NewTelescopePrecision), "New telescope precision must be a number.");
                        else if (prec < 0)
                            AddError(nameof(NewTelescopePrecision), "New telescope precision must be non-negative.");
                    }
                    break;

                case nameof(SelectedLocationId):
                case nameof(UseExistingLocation):
                    if (UseExistingLocation)
                    {
                        if (SelectedLocationId == Guid.Empty)
                            AddError(nameof(SelectedLocationId), "Select an existing location.");
                    }
                    break;

                case nameof(NewLocationLatitude):
                    if (!UseExistingLocation)
                    {
                        if (!double.TryParse(NewLocationLatitude, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out var la))
                            AddError(nameof(NewLocationLatitude), "New location latitude must be a number.");
                        else if (la < -90 || la > 90)
                            AddError(nameof(NewLocationLatitude), "Latitude must be between -90 and 90.");
                    }
                    break;

                case nameof(NewLocationLongitude):
                    if (!UseExistingLocation)
                    {
                        if (!double.TryParse(NewLocationLongitude, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out var lo))
                            AddError(nameof(NewLocationLongitude), "New location longitude must be a number.");
                        else if (lo < -180 || lo > 180)
                            AddError(nameof(NewLocationLongitude), "Longitude must be between -180 and 180.");
                    }
                    break;

                default:
                    break;
            }
        }

        // Validate all properties and return list of errors (compatibility)
        public List<string> Validate()
        {
            ValidateAll();
            return _errors.SelectMany(kv => kv.Value).ToList();
        }

        // Run validation across all relevant properties
        public void ValidateAll()
        {
            // clear all
            var keys = _errors.Keys.ToList();
            foreach (var k in keys) _errors.TryRemove(k, out _);

            // explicit invoke on all properties to populate _errors
            ValidateProperty(nameof(Designation));
            ValidateProperty(nameof(AltitudeText));
            ValidateProperty(nameof(Target));
            ValidateProperty(nameof(Timestamp));

            ValidateProperty(nameof(UseExistingTelescope));
            ValidateProperty(nameof(SelectedTelescopeId));
            ValidateProperty(nameof(NewTelescopeLabel));
            ValidateProperty(nameof(NewTelescopePrecision));

            ValidateProperty(nameof(UseExistingLocation));
            ValidateProperty(nameof(SelectedLocationId));
            ValidateProperty(nameof(NewLocationLatitude));
            ValidateProperty(nameof(NewLocationLongitude));

            // raise ErrorsChanged for all properties to update bindings
            var allProps = new[]
            {
                nameof(Designation),
                nameof(AltitudeText),
                nameof(Target),
                nameof(Timestamp),
                nameof(UseExistingTelescope),
                nameof(SelectedTelescopeId),
                nameof(NewTelescopeLabel),
                nameof(NewTelescopePrecision),
                nameof(UseExistingLocation),
                nameof(SelectedLocationId),
                nameof(NewLocationLatitude),
                nameof(NewLocationLongitude)
            };

            foreach (var p in allProps)
                ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(p));

            // also notify HasErrors changed
            OnPropertyChanged(nameof(HasErrors));
        }

        // Build SatelliteDto from viewmodel (SatelliteId generated)
        public SatelliteDto CreateSatelliteDto()
        {
            double.TryParse(AltitudeText, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out var alt);

            // Determine telescope label:
            // - if using existing telescope, try to find its label from lookups (Telescopes)
            // - if creating new telescope, use NewTelescopeLabel
            string telescopeLabel = null;
            if (UseExistingTelescope)
            {
                // Telescopes je postavljeno kroz SetLookups() prije otvaranja dijaloga
                var tel = Telescopes?.FirstOrDefault(t => t.TelescopeId == SelectedTelescopeId);
                telescopeLabel = tel?.Label;
            }
            else
            {
                telescopeLabel = NewTelescopeLabel?.Trim();
            }

            var sat = new SatelliteDto
            {
                SatelliteId = Guid.NewGuid(),
                Designation = Designation?.Trim(),
                Position = Position ?? string.Empty,
                Altitude = alt,
                Target = Target?.Trim(),
                Timestamp = Timestamp ?? DateTime.UtcNow,
                // store the telescope label (if available) — server will use it to find/create telescope
                Telescope = string.IsNullOrWhiteSpace(telescopeLabel) ? null : telescopeLabel
            };

            return sat;
        }

        // INotifyPropertyChanged
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
