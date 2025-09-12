using Client.ViewModels;
using Common.Dtos;
using System;
using System.Collections.Generic;
using System.Windows;

namespace Client.View
{
    public partial class AddSatelliteWindow : Window
    {
        private readonly AddSatelliteViewModel _vm;

        // result
        public SatelliteDto SatelliteDto { get; private set; }

        public AddSatelliteWindow()
        {
            InitializeComponent();

            _vm = new AddSatelliteViewModel();
            DataContext = _vm;

            Loaded += AddSatelliteWindow_Loaded;
        }

        private void AddSatelliteWindow_Loaded(object sender, RoutedEventArgs e)
        {
            // ensure default timestamp
            if (_vm.Timestamp == default) _vm.Timestamp = DateTime.Now;
        }

        /// <summary>
        /// Populate combos before showing. Call from MainViewModel.
        /// </summary>
        public void SetLookups(IEnumerable<TelescopeDto> telescopes, IEnumerable<LocationDto> locations)
        {
            _vm.SetLookups(telescopes, locations);
        }

        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            var errors = _vm.Validate();
            if (errors.Count > 0)
            {
                MessageBox.Show($"Please fix the following errors:\n\n{string.Join("\n", errors)}", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            SatelliteDto = _vm.CreateSatelliteDto();
            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        // ---------------------
        // Compatibility wrappers
        // ---------------------

        // Telescope wrappers
        public bool UseExistingTelescope
        {
            get => _vm.UseExistingTelescope;
            set => _vm.UseExistingTelescope = value;
        }

        public Guid SelectedTelescopeId
        {
            get => _vm.SelectedTelescopeId;
            set => _vm.SelectedTelescopeId = value;
        }

        public string NewTelescopeLabel
        {
            get => _vm.NewTelescopeLabel;
            set => _vm.NewTelescopeLabel = value;
        }

        public string NewTelescopePrecision
        {
            get => _vm.NewTelescopePrecision;
            set => _vm.NewTelescopePrecision = value;
        }

        // Location wrappers
        public bool UseExistingLocation
        {
            get => _vm.UseExistingLocation;
            set => _vm.UseExistingLocation = value;
        }

        public Guid SelectedLocationId
        {
            get => _vm.SelectedLocationId;
            set => _vm.SelectedLocationId = value;
        }

        // backwards-compatible names
        public string NewLocationLat
        {
            get => _vm.NewLocationLatitude;
            set => _vm.NewLocationLatitude = value;
        }

        public string NewLocationLon
        {
            get => _vm.NewLocationLongitude;
            set => _vm.NewLocationLongitude = value;
        }

        // also expose lists if needed
        public IEnumerable<TelescopeDto> Telescopes => _vm.Telescopes;
        public IEnumerable<LocationDto> Locations => _vm.Locations;
    }
}
