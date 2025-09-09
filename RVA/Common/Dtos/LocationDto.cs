using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Common.Dtos
{
    [DataContract]
    public class LocationDto
    {
        [DataMember]
        public Guid LocationId { get; set; }
        [DataMember]
        public double Latitude { get; set; }
        [DataMember]
        public double Longitude { get; set; }
        [DataMember]
        public List<Guid> Observatories { get; set; }

        public string Display => $"{Latitude:F4}, {Longitude:F4}";
    }
}
