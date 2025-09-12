using Common.Dtos;

namespace Common.Adapter
{
    public interface ISatelliteAdapter
    {
        ObservatoryDto ToObservatoryDto();
        AdapterResult ToResult();
    }
}
