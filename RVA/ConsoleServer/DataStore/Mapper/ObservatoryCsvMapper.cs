using System;
using System.Globalization;
using Common.Dtos;
using Common.Enums;

namespace ConsoleServer.DataStore
{
    public class ObservatoryCsvMapper : ICsvMapper<ObservatoryDto>
    {
        public string Header =>
            "Id,Name,ObservedObject,ObservationDate,TelescopeType,TelescopeLabel,TelescopePrecision,Latitude,Longitude,State";

        public ObservatoryDto FromCsv(string[] parts)
        {
            return new ObservatoryDto
            {
                Id = Guid.Parse(parts[0]),
                Name = parts[1],
                ObservedObject = parts[2],
                ObservationDate = DateTime.Parse(parts[3], CultureInfo.InvariantCulture),
                UtilizedTelescope = new TelescopeDto
                {
                    Type = (TelescopeType)Enum.Parse(typeof(TelescopeType), parts[4]),
                    Label = parts[5],
                    Precision = double.Parse(parts[6], CultureInfo.InvariantCulture)
                },
                ObservatoryLocation = new LocationDto
                {
                    Latitude = double.Parse(parts[7], CultureInfo.InvariantCulture),
                    Longitude = double.Parse(parts[8], CultureInfo.InvariantCulture)
                },
                State = (ObservatoryState)Enum.Parse(typeof(ObservatoryState), parts[9])
            };
        }

        public string ToCsv(ObservatoryDto o)
        {
            return $"{o.Id},{o.Name},{o.ObservedObject},{o.ObservationDate.ToString("o", CultureInfo.InvariantCulture)}," +
                   $"{o.UtilizedTelescope.Type},{o.UtilizedTelescope.Label},{o.UtilizedTelescope.Precision}," +
                   $"{o.ObservatoryLocation.Latitude},{o.ObservatoryLocation.Longitude},{o.State}";
        }
    }
}
