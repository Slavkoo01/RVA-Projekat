
namespace ConsoleServer.DataStore.DataStoreStrategyPicker
{
    public interface IStrategyPicker<T>
    {
        IDataStoreStrategy<T> Choose();
    }
}
