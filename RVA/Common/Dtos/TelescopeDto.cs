using Common.Enums;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Common.Dtos
{
    [DataContract]
    public class TelescopeDto
    {
        [DataMember]
        public Guid TelescopeId { get; set; }
        [DataMember]
        public TelescopeType Type { get; set; }
        [DataMember]
        public string Label { get; set; }
        [DataMember]
        public double Precision { get; set; }
        [DataMember]
        public List<Guid> Observatories { get; set; }
    }
}
