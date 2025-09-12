using Common.Dtos;
using ConsoleServer.DataStore.Mapper;
using System;

namespace ConsoleServer.DataStore.DataStoreStrategyPicker
{
    public class SateliteStrategyPicker : IStrategyPicker<SatelliteDto>
    {
        public IDataStoreStrategy<SatelliteDto> Choose()
        {
            Console.WriteLine("Choose storage format:");
            Console.WriteLine("1 - XML");
            Console.WriteLine("2 - JSON");
            Console.WriteLine("3 - CSV");
            Console.Write("Your choice: ");
            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    return new XmlDataStore<SatelliteDto>("satellite.xml");

                case "2":
                    return new JsonDataStore<SatelliteDto>("satellite.json");

                case "3":
                    return new CsvDataStore<SatelliteDto>("satellite.csv", new SatelliteCsvMapper());

                default:
                    return new JsonDataStore<SatelliteDto>("satellite.json");
            }
        }
    }
}
