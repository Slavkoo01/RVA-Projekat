using Common.Enums;
using System.Runtime.Serialization;

namespace Common.Dtos
{
    [DataContract]
    public class TelescopeDto
    {
        [DataMember]
        public TelescopeType Type { get; set; }
        [DataMember]
        public string Label { get; set; }
        [DataMember]
        public double Precision { get; set; }
    }
}
