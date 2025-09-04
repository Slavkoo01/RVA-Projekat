using Common.Enums;

namespace Common.Dtos
{
    public class TelescopeDto
    {
        public TelescopeType Type { get; set; }
        public string Label { get; set; }
        public double Precision { get; set; }
    }
}
