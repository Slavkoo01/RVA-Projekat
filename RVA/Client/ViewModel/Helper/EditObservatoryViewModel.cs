using Common.Dtos;
using Common.Enums;
using System.ComponentModel;

namespace Client.ViewModel.Helper
{
    public class EditObservatoryViewModel : INotifyPropertyChanged
    {
        private readonly ObservatoryDto _dto;

        public EditObservatoryViewModel(ObservatoryDto dto)
        {
            _dto = dto ?? throw new ArgumentNullException(nameof(dto));
            if (_dto.UtilizedTelescope == null) _dto.UtilizedTelescope = new TelescopeDto();
            if (_dto.ObservatoryLocation == null) _dto.ObservatoryLocation = new LocationDto();
        }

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

        public TelescopeType TelescopeType
        {
            get => _dto.UtilizedTelescope.Type;
            set
            {
                if (_dto.UtilizedTelescope.Type != value)
                {
                    _dto.UtilizedTelescope.Type = value;
                    OnPropertyChanged(nameof(TelescopeType));
                }
            }
        }

        public string TelescopeLabel
        {
            get => _dto.UtilizedTelescope.Label;
            set
            {
                if (_dto.UtilizedTelescope.Label != value)
                {
                    _dto.UtilizedTelescope.Label = value;
                    OnPropertyChanged(nameof(TelescopeLabel));
                }
            }
        }

        public string TelescopePrecision
        {
            get => _dto.UtilizedTelescope.Precision.ToString();
            set
            {
                if (double.TryParse(value, out var dbl))
                {
                    if (Math.Abs(_dto.UtilizedTelescope.Precision - dbl) > double.Epsilon)
                    {
                        _dto.UtilizedTelescope.Precision = dbl;
                        OnPropertyChanged(nameof(TelescopePrecision));
                    }
                }
            }
        }

        public string Latitude
        {
            get => _dto.ObservatoryLocation?.Latitude.ToString();
            set
            {
                if (double.TryParse(value, out var dbl))
                {
                    if (_dto.ObservatoryLocation == null) _dto.ObservatoryLocation = new LocationDto();
                    if (Math.Abs(_dto.ObservatoryLocation.Latitude - dbl) > double.Epsilon)
                    {
                        _dto.ObservatoryLocation.Latitude = dbl;
                        OnPropertyChanged(nameof(Latitude));
                    }
                }
            }
        }

        public string Longitude
        {
            get => _dto.ObservatoryLocation?.Longitude.ToString();
            set
            {
                if (double.TryParse(value, out var dbl))
                {
                    if (_dto.ObservatoryLocation == null) _dto.ObservatoryLocation = new LocationDto();
                    if (Math.Abs(_dto.ObservatoryLocation.Longitude - dbl) > double.Epsilon)
                    {
                        _dto.ObservatoryLocation.Longitude = dbl;
                        OnPropertyChanged(nameof(Longitude));
                    }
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

        // Helpers for ComboBoxes
        public IEnumerable<TelescopeType> TelescopeTypes => Enum.GetValues(typeof(TelescopeType)).Cast<TelescopeType>();
        public IEnumerable<ObservatoryState> ObservatoryStates => Enum.GetValues(typeof(ObservatoryState)).Cast<ObservatoryState>();

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
