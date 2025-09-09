using Common.Dtos;
using System;
using System.Globalization;
using System.Linq;

namespace ConsoleServer.DataStore.Mapper
{
    public class LocationCsvMapper : ICsvMapper<LocationDto>
    {
        public string Header => "LocationId,Latitude,Longitude,Observatories";

        public LocationDto FromCsv(string[] parts)
        {
            return new LocationDto
            {
                LocationId = Guid.Parse(parts[0]),
                Latitude = double.Parse(parts[1], CultureInfo.InvariantCulture),
                Longitude = double.Parse(parts[2], CultureInfo.InvariantCulture),
                Observatories = parts.Length > 3 && !string.IsNullOrWhiteSpace(parts[3])
                    ? parts[3].Split('|').Select(Guid.Parse).ToList()
                    : new System.Collections.Generic.List<Guid>()
            };
        }

        public string ToCsv(LocationDto entity)
        {
            var observatories = entity.Observatories != null && entity.Observatories.Count > 0
                ? string.Join("|", entity.Observatories)
                : string.Empty;

            return $"{entity.LocationId},{entity.Latitude.ToString(CultureInfo.InvariantCulture)},{entity.Longitude.ToString(CultureInfo.InvariantCulture)},{observatories}";
        }
    }
}
