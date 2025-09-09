using Common.Dtos;
using ConsoleServer.DataStore.Mapper;
using System;

namespace ConsoleServer.DataStore.DataStoreStrategyPicker
{
    public class LocationStrategyPicker : IStrategyPicker<LocationDto>
    {
        public IDataStoreStrategy<LocationDto> Choose()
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
                    return new XmlDataStore<LocationDto>("location.xml");

                case "2":
                    return new JsonDataStore<LocationDto>("location.json");

                case "3":
                    return new CsvDataStore<LocationDto>("location.csv", new LocationCsvMapper());

                default:
                    return new JsonDataStore<LocationDto>("location.json");
            }
        }
    }
}
