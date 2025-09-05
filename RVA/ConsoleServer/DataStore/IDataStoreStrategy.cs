using System.Collections.Generic;

namespace ConsoleServer.DataStore
{
    public interface IDataStoreStrategy<T>
    {
        List<T> Load();
        void Save(List<T> data);
    }
}
