using Common.Dtos;
using Common.Enums;
using System;

namespace Common.Adapter
{
    public class SatelliteAdapter : ISatelliteAdapter
    {
        private readonly SatelliteObservationDto _observation;
        private readonly SatelliteDto _satellite;

        public SatelliteAdapter(SatelliteObservationDto observation, SatelliteDto satellite)
        {
            _observation = observation ?? throw new ArgumentNullException(nameof(observation));
            _satellite = satellite ?? throw new ArgumentNullException(nameof(satellite));
        }

        public ObservatoryDto ToObservatoryDto()
        {
            // kreiramo novu lokaciju
            var location = new LocationDto
            {
                LocationId = Guid.NewGuid(),
                Latitude = ExtractLatitude(_satellite.Position),
                Longitude = ExtractLongitude(_satellite.Position),
                Observatories = new System.Collections.Generic.List<Guid>()
            };

            // kreiramo dummy teleskop
            var telescope = new TelescopeDto
            {
                TelescopeId = Guid.NewGuid(),
                Type = TelescopeType.REFLECTING, // možeš podesiti prema logici ili default
                Label = _observation.Telescope ?? "Satellite Telescope",
                Precision = 1.0,
                Observatories = new System.Collections.Generic.List<Guid>()
            };

            // kreiramo observatoriju
            var observatory = new ObservatoryDto
            {
                Id = Guid.NewGuid(),
                Name = $"Satellite {_satellite.Designation}",
                ObservedObject = _observation.Target,
                ObservationDate = _observation.Timestamp,
                TelescopeId = telescope.TelescopeId,
                LocationId = location.LocationId,
                State = ObservatoryState.ACTIVE
            };

            // povežemo relacije
            location.Observatories.Add(observatory.Id);
            telescope.Observatories.Add(observatory.Id);

            // ovde bi možda dodao u neke centralne liste ako koristiš `Lists.*`
            // Lists.locationDtos.Add(location);
            // Lists.telescopeDtos.Add(telescope);
            // Lists.observatoryDtos.Add(observatory);

            return observatory;
        }

        private double ExtractLatitude(string position)
        {
            if (!string.IsNullOrEmpty(position))
            {
                var parts = position.Split(',');
                if (parts.Length == 2 && double.TryParse(parts[0], out double lat))
                {
                    return lat;
                }
            }
            return 0.0;
        }

        private double ExtractLongitude(string position)
        {
            if (!string.IsNullOrEmpty(position))
            {
                var parts = position.Split(',');
                if (parts.Length == 2 && double.TryParse(parts[1], out double lon))
                {
                    return lon;
                }
            }
            return 0.0;
        }
    }
}
