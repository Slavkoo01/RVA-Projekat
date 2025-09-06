using System;
using Common.Enums;

namespace Common.Dtos
{
    public class ObservatoryDto
    {
        public Guid Id { get; set; } 
        public string Name { get; set; }
        public string ObservedObject { get; set; }
        public DateTime ObservationDate { get; set; }

        public TelescopeDto UtilizedTelescope { get; set; }
        public LocationDto ObservatoryLocation { get; set; }

        public ObservatoryState State { get; set; }
    }
}
