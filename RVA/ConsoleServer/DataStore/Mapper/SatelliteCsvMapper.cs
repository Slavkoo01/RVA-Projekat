using Common.Dtos;
using System;
using System.Globalization;

namespace ConsoleServer.DataStore.Mapper
{
    public class SatelliteCsvMapper : ICsvMapper<SatelliteDto>
    {
        // Redosled kolona: polja iz SatelliteObservationDto, pa polja iz SatelliteDto
        public string Header => "Target,Timestamp,Telescope,SatelliteId,Designation,Position,Altitude";

        public SatelliteDto FromCsv(string[] parts)
        {
            if (parts == null) throw new ArgumentNullException(nameof(parts));
            if (parts.Length < 7) throw new ArgumentException("CSV parts length is less than expected for SatelliteDto (expected 7)");

            string Get(int i) => Unescape(parts[i]?.Trim() ?? string.Empty);

            var target = Get(0);

            // pokušaj parsiranja ISO 8601 ("o") pa fallback na opšte parsiranje
            var timestampStr = Get(1);
            DateTime timestamp = DateTime.MinValue;
            if (!string.IsNullOrEmpty(timestampStr))
            {
                if (!DateTime.TryParseExact(timestampStr, "o", CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out timestamp)
                    && !DateTime.TryParse(timestampStr, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out timestamp))
                {
                    timestamp = DateTime.MinValue; // default ako ne može da se parsira
                }
            }

            var telescope = Get(2);

            Guid satelliteId = Guid.Empty;
            Guid.TryParse(Get(3), out satelliteId);

            var designation = Get(4);
            var position = Get(5);

            var altitudeStr = Get(6);
            double altitude = 0.0;
            double.TryParse(altitudeStr, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out altitude);

            return new SatelliteDto
            {
                Target = target,
                Timestamp = timestamp,
                Telescope = telescope,
                SatelliteId = satelliteId,
                Designation = designation,
                Position = position,
                Altitude = altitude
            };
        }

        public string ToCsv(SatelliteDto entity)
        {
            if (entity == null) throw new ArgumentNullException(nameof(entity));

            // Timestamp u "round-trip" ISO 8601 formatu ako nije default
            var timestampStr = entity.Timestamp != DateTime.MinValue
                ? entity.Timestamp.ToString("o", CultureInfo.InvariantCulture)
                : string.Empty;

            var parts = new[]
            {
                Escape(entity.Target ?? string.Empty),
                Escape(timestampStr),
                Escape(entity.Telescope ?? string.Empty),
                Escape(entity.SatelliteId.ToString()),
                Escape(entity.Designation ?? string.Empty),
                Escape(entity.Position ?? string.Empty),
                Escape(entity.Altitude.ToString(CultureInfo.InvariantCulture))
            };

            return string.Join(",", parts);
        }

        // Ako polje je quoted CSV (npr. "some, text") -> izbaci spoljne navodnike i zameni "" sa "
        private static string Unescape(string s)
        {
            if (string.IsNullOrEmpty(s)) return string.Empty;
            if (s.Length >= 2 && s[0] == '"' && s[s.Length - 1] == '"')
            {
                var inner = s.Substring(1, s.Length - 2);
                return inner.Replace("\"\"", "\"");
            }
            return s;
        }

        // Ako polje sadrži zarez, navodnik ili novi red, obavezno ga stavimo u navodnike i dvostruko escapujemo "
        private static string Escape(string s)
        {
            if (s == null) return string.Empty;
            if (s.Contains(",") || s.Contains("\"") || s.Contains("\r") || s.Contains("\n"))
            {
                return $"\"{s.Replace("\"", "\"\"")}\"";
            }
            return s;
        }
    }
}
