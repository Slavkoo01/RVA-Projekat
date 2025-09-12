using Common.Dtos;
using Common.Enums;
using System;
using System.Globalization;

namespace Common.Adapter
{
    public class SatelliteAdapter : ISatelliteAdapter
    {
        private readonly SatelliteObservationDto _obs;
        private readonly SatelliteDto _sat;

        public SatelliteAdapter(SatelliteObservationDto observation, SatelliteDto satellite)
        {
            _obs = observation ?? throw new ArgumentNullException(nameof(observation));
            _sat = satellite ?? throw new ArgumentNullException(nameof(satellite));
        }

        // old interface method kept for compatibility if needed
        public ObservatoryDto ToObservatoryDto() => ToResult().Observatory;

        // new richer API
        public AdapterResult ToResult()
        {
            var result = new AdapterResult();

            // --- location ---
            double lat = 0.0, lon = 0.0;
            ParsePosition(_sat.Position, out lat, out lon);

            var location = new LocationDto
            {
                LocationId = Guid.NewGuid(),
                Latitude = lat,
                Longitude = lon,
                Observatories = new System.Collections.Generic.List<Guid>()
            };

            // --- telescope: choose label from observation or satellite --
            var telLabel = string.IsNullOrWhiteSpace(_obs.Telescope) ? $"Satellite {_sat.Designation}" : _obs.Telescope;

            // precision: use altitude as proxy, or default
            double precision = 1.0;
            if (!double.IsNaN(_sat.Altitude) && _sat.Altitude > 0)
            {
                // simple heuristic: higher altitude -> lower precision? pick something sensible
                precision = Math.Max(0.0001, Math.Round(Math.Log10(_sat.Altitude + 10) * 0.1 + 0.1, 4));
            }

            var telescope = new TelescopeDto
            {
                TelescopeId = Guid.NewGuid(),
                Type = TelescopeType.REFLECTING,
                Label = telLabel,
                Precision = precision,
                Observatories = new System.Collections.Generic.List<Guid>()
            };

            // --- observatory ---
            var obsDto = new ObservatoryDto
            {
                Id = Guid.NewGuid(),
                Name = $"Satellite {_sat.Designation}",
                ObservedObject = _obs.Target ?? "(unknown)",
                ObservationDate = _obs.Timestamp != default ? _obs.Timestamp : DateTime.UtcNow,
                TelescopeId = telescope.TelescopeId,
                LocationId = location.LocationId,
                State = ObservatoryState.ACTIVE
            };

            // link local lists (adapter-local)
            location.Observatories.Add(obsDto.Id);
            telescope.Observatories.Add(obsDto.Id);
            

            result.LocationToCreate = location;
            result.TelescopeToCreate = telescope;
            result.Observatory = obsDto;

            return result;
        }

        private void ParsePosition(string pos, out double lat, out double lon)
        {
            lat = lon = 0.0;
            if (string.IsNullOrWhiteSpace(pos)) return;

            // očekujemo "lat,lon" ali rukujemo i drugim separatorima/formatima
            var sep = pos.Contains(",") ? ',' : (pos.Contains(";") ? ';' : (pos.Contains(" ") ? ' ' : '\0'));
            if (sep == '\0')
            {
                // fallback: try to parse as pair of numbers separated by something else
                return;
            }

            var parts = pos.Split(sep);
            if (parts.Length < 2) return;

            double.TryParse(parts[0].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out lat);
            double.TryParse(parts[1].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out lon);
        }
    }
}
