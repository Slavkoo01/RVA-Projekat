using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;

namespace ConsoleServer.DataStore
{
    public class XmlDataStore<T> : IDataStoreStrategy<T>
    {
        private readonly string _filePath;

        public XmlDataStore(string filePath)
        {
            _filePath = filePath;
        }

        public List<T> Load()
        {
            if (!File.Exists(_filePath)) return new List<T>();

            using (var fs = new FileStream(_filePath, FileMode.Open))
            {
                var serializer = new XmlSerializer(typeof(List<T>));
                return (List<T>)serializer.Deserialize(fs);
            }
        }

        public void Save(List<T> data)
        {
            using (var fs = new FileStream(_filePath, FileMode.Create))
            {
                var serializer = new XmlSerializer(typeof(List<T>));
                serializer.Serialize(fs, data);
            }
        }
    }
}
