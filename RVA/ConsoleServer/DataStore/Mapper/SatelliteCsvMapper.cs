using Common.Dtos;
using System;
using System.Globalization;

namespace ConsoleServer.DataStore.Mapper
{
    public class SatelliteCsvMapper : ICsvMapper<SatelliteDto>
    {
        public string Header => "SatelliteId,Designation,Position,Altitude";

        public SatelliteDto FromCsv(string[] parts)
        {
            if (parts == null) throw new ArgumentNullException(nameof(parts));
            if (parts.Length < 4) throw new ArgumentException("CSV parts length is less than expected for SatelliteDto");

            return new SatelliteDto
            {
                SatelliteId = Guid.Parse(parts[0]),
                Designation = string.IsNullOrEmpty(parts[1]) ? string.Empty : parts[1],
                Position = string.IsNullOrEmpty(parts[2]) ? string.Empty : parts[2],
                Altitude = double.TryParse(parts[3], NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out var alt) ? alt : 0.0
            };
        }

        public string ToCsv(SatelliteDto entity)
        {
            if (entity == null) throw new ArgumentNullException(nameof(entity));

            var designation = entity.Designation ?? string.Empty;
            var position = entity.Position ?? string.Empty;
            var altitude = entity.Altitude.ToString(CultureInfo.InvariantCulture);

            return $"{entity.SatelliteId},{designation},{position},{altitude}";
        }
    }
}
