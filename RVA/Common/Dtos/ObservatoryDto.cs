using System;
using System.Runtime.Serialization;
using Common.Enums;

namespace Common.Dtos
{
    [DataContract]
    public class ObservatoryDto
    {
        [DataMember]
        public Guid Id { get; set; }
        [DataMember]
        public string Name { get; set; }
        [DataMember]
        public string ObservedObject { get; set; }
        [DataMember]
        public DateTime ObservationDate { get; set; }
        [DataMember]
        public Guid TelescopeId { get; set; }
        [DataMember]
        public Guid LocationId { get; set; }
        [DataMember]
        public ObservatoryState State { get; set; }
    }
}
