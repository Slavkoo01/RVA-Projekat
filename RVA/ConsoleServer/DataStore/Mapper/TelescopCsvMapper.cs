using Common.Dtos;
using Common.Enums;
using System;
using System.Globalization;
using System.Linq;

namespace ConsoleServer.DataStore.Mapper
{
    public class TelescopCsvMapper : ICsvMapper<TelescopeDto>
    {
        public string Header => "TelescopeId,Type,Label,Precision,Observatories";

        public TelescopeDto FromCsv(string[] parts)
        {
            return new TelescopeDto
            {
                TelescopeId = Guid.Parse(parts[0]),
                Type = (TelescopeType)Enum.Parse(typeof(TelescopeType), parts[1]),
                Label = parts[2],
                Precision = double.Parse(parts[3], CultureInfo.InvariantCulture),
                Observatories = parts.Length > 4 && !string.IsNullOrWhiteSpace(parts[4])
                    ? parts[4].Split('|').Select(Guid.Parse).ToList()
                    : new System.Collections.Generic.List<Guid>()
            };
        }

        public string ToCsv(TelescopeDto entity)
        {
            var observatories = entity.Observatories != null && entity.Observatories.Count > 0
                ? string.Join("|", entity.Observatories)
                : string.Empty;

            return $"{entity.TelescopeId},{entity.Type},{entity.Label},{entity.Precision.ToString(CultureInfo.InvariantCulture)},{observatories}";
        }
    }
}
