using Common.Dtos;
using System;

namespace ConsoleServer.DataStore.DataStoreStrategyPicker
{
    public class ObservatoryStrategyPicker : IStrategyPicker<ObservatoryDto>
    {
        public IDataStoreStrategy<ObservatoryDto> Choose()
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
                    return new XmlDataStore<ObservatoryDto>("observatories.xml");

                case "2":
                    return new JsonDataStore<ObservatoryDto>("observatories.json");

                case "3":
                    return new CsvDataStore<ObservatoryDto>("observatories.csv", new ObservatoryCsvMapper());

                default:
                    return new JsonDataStore<ObservatoryDto>("observatories.json");
            }
        }
    }
}