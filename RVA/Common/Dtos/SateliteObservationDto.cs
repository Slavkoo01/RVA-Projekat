using System;
using System.Runtime.Serialization;

namespace Common.Dtos
{
    [KnownType(typeof(SatelliteDto))]
    [DataContract]
    public abstract class SatelliteObservationDto
    {
        [DataMember]
        public string Target { get; set; }
        [DataMember]
        public DateTime Timestamp { get; set; }
        [DataMember]
        public string Telescope { get; set; }
    }
}
