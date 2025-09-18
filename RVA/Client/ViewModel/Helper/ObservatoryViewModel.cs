using Common.Dtos;
using Common.Enums;

namespace Client.ViewModels
{
    public class ObservatoryViewModel
    {
        public ObservatoryViewModel(ObservatoryDto dto)
        {
            Dto = dto ?? throw new ArgumentNullException(nameof(dto));
        }

        public ObservatoryDto Dto { get; }

        public Guid Id => Dto.Id;
        public string Name => Dto.Name;
        public string ObservedObject => Dto.ObservedObject;
        public DateTime ObservationDate => Dto.ObservationDate;
        public ObservatoryState State => Dto.State;
        public string TelescopeLabel { get; set; }
        public string LocationDisplay { get; set; }
    }
}
