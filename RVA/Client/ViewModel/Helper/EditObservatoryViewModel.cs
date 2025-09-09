using Common.Dtos;
using Common.Enums;
using System.ComponentModel;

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
        public IEnumerable<TelescopeDto> AllTelescopes { get; set; } = Enumerable.Empty<TelescopeDto>();
        public IEnumerable<LocationDto> AllLocations { get; set; } = Enumerable.Empty<LocationDto>();

        // For enum ComboBoxes
        public IEnumerable<TelescopeType> TelescopeTypes => Enum.GetValues(typeof(TelescopeType)).Cast<TelescopeType>();
        public IEnumerable<ObservatoryState> ObservatoryStates => Enum.GetValues(typeof(ObservatoryState)).Cast<ObservatoryState>();

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
