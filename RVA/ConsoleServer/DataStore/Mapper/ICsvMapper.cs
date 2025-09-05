namespace ConsoleServer.DataStore
{
    public interface ICsvMapper<T>
    {
        T FromCsv(string[] parts);
        string ToCsv(T entity);
        string Header { get; }
    }
}
