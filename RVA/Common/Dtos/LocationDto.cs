using System.Runtime.Serialization;

namespace Common.Dtos
{
    [DataContract]
    public class LocationDto
    {
        [DataMember]
        public double Latitude { get; set; }
        [DataMember]
        public double Longitude { get; set; }
    }
}
