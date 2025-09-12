using Common.Dtos;
using System.Collections.Generic;

namespace ConsoleServer.Repository
{
    public static class Lists
    {
        public static List<ObservatoryDto> observatoryDtos = new List<ObservatoryDto>();
        public static List<TelescopeDto> telescopeDtos = new List<TelescopeDto>();
        public static List<LocationDto> locationDtos = new List<LocationDto>();
        public static List<SatelliteDto> satelliteDtos = new List<SatelliteDto>();
    }
}
