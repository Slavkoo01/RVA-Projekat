using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ConsoleServer.DataStore
{
    public class CsvDataStore<T> : IDataStoreStrategy<T>
    {
        private readonly string _filePath;
        private readonly ICsvMapper<T> _mapper;

        public CsvDataStore(string filePath, ICsvMapper<T> mapper)
        {
            _filePath = filePath;
            _mapper = mapper;
        }

        public List<T> Load()
        {
            if (!File.Exists(_filePath)) return new List<T>();

            var lines = File.ReadAllLines(_filePath).Skip(1); // skip header
            var list = new List<T>();

            foreach (var line in lines)
            {
                var parts = line.Split(',');
                if (parts.Length == 0) continue;
                list.Add(_mapper.FromCsv(parts));
            }

            return list;
        }

        public void Save(List<T> data)
        {
            using (var writer = new StreamWriter(_filePath))
            {
                writer.WriteLine(_mapper.Header);

                foreach (var item in data)
                {
                    writer.WriteLine(_mapper.ToCsv(item));
                }
            }
        }
    }
}
