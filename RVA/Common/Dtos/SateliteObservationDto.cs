using System;

namespace Common.Dtos
{
    public class SatelliteObservationDto
    {
        public string Target { get; set; }
        public DateTime Timestamp { get; set; }
        public string Telescope { get; set; }

        public SatelliteDto Satellite { get; set; }
    }
}
