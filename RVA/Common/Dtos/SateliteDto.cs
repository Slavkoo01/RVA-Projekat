using System;
using System.Runtime.Serialization;

namespace Common.Dtos
{
    [DataContract]
    public class SatelliteDto : SatelliteObservationDto
    {
        [DataMember]
        public Guid SatelliteId { get; set; }
        [DataMember]
        public string Designation { get; set; }
        [DataMember]
        public string Position { get; set; }
        [DataMember]
        public double Altitude { get; set; }
    }
}
