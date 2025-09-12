namespace Common.Dtos
{
    public class AdapterResult
    {
        public ObservatoryDto Observatory { get; set; }
        public TelescopeDto TelescopeToCreate { get; set; }
        public LocationDto LocationToCreate { get; set; }
    }
}
