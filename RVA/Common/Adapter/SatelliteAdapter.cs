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
            _observation = observation;
            _satellite = satellite;
        }

        public ObservatoryDto ToObservatoryDto()
        {
            return new ObservatoryDto
            {
                Id = Guid.NewGuid(),
                Name = $"Satellite {_satellite.Designation}",
                ObservedObject = _observation.Target,
                ObservationDate = _observation.Timestamp,
                UtilizedTelescope = new TelescopeDto
                {
                    Type = TelescopeType.REFLECTING, 
                    Label = _observation.Telescope,
                    Precision = 1.0 
                },
                ObservatoryLocation = new LocationDto
                {
                    Latitude = ExtractLatitude(_satellite.Position),
                    Longitude = ExtractLongitude(_satellite.Position)
                },
                State = ObservatoryState.ACTIVE
            };
        }

        private double ExtractLatitude(string position)
        {
           if(string.IsNullOrEmpty(position)) 
            {
                var parts = position.Split(',');
                if (parts.Length == 2 &&
                   double.TryParse(parts[0], out double lat))
                {
                    return lat;
                }
            }
            return 0.0;
        }

        private double ExtractLongitude(string position)
        {
            if (string.IsNullOrEmpty(position))
            {
                var parts = position.Split(',');
                if (parts.Length == 2 &&
                   double.TryParse(parts[1], out double log))
                {
                    return log;
                }
            }
            return 0.0;
        }
    }
}
