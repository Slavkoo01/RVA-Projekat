using Common.Dtos;
using ConsoleServer.DataStore.Mapper;
using System;

namespace ConsoleServer.DataStore.DataStoreStrategyPicker
{
    public class TelescopStrategyPicker : IStrategyPicker<TelescopeDto>
    {
        public IDataStoreStrategy<TelescopeDto> Choose()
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
                    return new XmlDataStore<TelescopeDto>("telescope.xml");

                case "2":
                    return new JsonDataStore<TelescopeDto>("telescope.json");

                case "3":
                    return new CsvDataStore<TelescopeDto>("telescope.csv", new TelescopCsvMapper());

                default:
                    return new JsonDataStore<TelescopeDto>("telescope.json");
            }
        }
    }
}
