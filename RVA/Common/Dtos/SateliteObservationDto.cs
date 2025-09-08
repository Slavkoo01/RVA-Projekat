using System;
using System.Runtime.Serialization;

namespace Common.Dtos
{
    [DataContract]
    public class SatelliteObservationDto
    {
        [DataMember]
        public string Target { get; set; }
        [DataMember]
        public DateTime Timestamp { get; set; }
        [DataMember]
        public string Telescope { get; set; }
        [DataMember]
        public SatelliteDto Satellite { get; set; }
    }
}
