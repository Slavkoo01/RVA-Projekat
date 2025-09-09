using System;
using System.Globalization;
using Common.Dtos;
using Common.Enums;

namespace ConsoleServer.DataStore
{
    public class ObservatoryCsvMapper : ICsvMapper<ObservatoryDto>
    {
        public string Header => "Id,Name,ObservedObject,ObservationDate,TelescopeId,LocationId,State";

        public ObservatoryDto FromCsv(string[] parts)
        {
            return new ObservatoryDto
            {
                Id = Guid.Parse(parts[0]),
                Name = parts[1],
                ObservedObject = parts[2],
                ObservationDate = DateTime.Parse(parts[3], CultureInfo.InvariantCulture),
                TelescopeId = Guid.Parse(parts[4]),
                LocationId = Guid.Parse(parts[5]),
                State = (ObservatoryState)Enum.Parse(typeof(ObservatoryState), parts[6])
            };
        }

        public string ToCsv(ObservatoryDto o)
        {
            return $"{o.Id},{o.Name},{o.ObservedObject},{o.ObservationDate.ToString("o", CultureInfo.InvariantCulture)},{o.TelescopeId},{o.LocationId},{o.State}";
        }
    }
}
