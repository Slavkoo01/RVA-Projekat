using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;

namespace ConsoleServer.DataStore
{
    public class JsonDataStore<T> : IDataStoreStrategy<T>
    {
        private readonly string _filePath;

        public JsonDataStore(string filePath)
        {
            _filePath = filePath;
        }

        public List<T> Load()
        {
            if (!File.Exists(_filePath)) return new List<T>();
            var json = File.ReadAllText(_filePath);
            return JsonConvert.DeserializeObject<List<T>>(json);
        }

        public void Save(List<T> data)
        {
            var json = JsonConvert.SerializeObject(data, Formatting.Indented);
            File.WriteAllText(_filePath, json);
        }
    }
}
