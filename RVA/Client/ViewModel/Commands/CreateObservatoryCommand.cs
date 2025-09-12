using Client.Services;
using Common.Dtos;

namespace Client.ViewModel.Commands
{
    public class CreateObservatoryCommand : IAppCommand
    {
        private readonly ObservatoryClient _client;
        private readonly ObservatoryDto _toCreate;
        private readonly Action<ObservatoryDto> _applyAddToUi;    // what VM should do to add the created item
        private readonly Action<Guid> _applyRemoveFromUi;        // what VM should do to remove (undo)
        private ObservatoryDto _created;

        public CreateObservatoryCommand(ObservatoryClient client,
                                        ObservatoryDto toCreate,
                                        Action<ObservatoryDto> applyAddToUi,
                                        Action<Guid> applyRemoveFromUi)
        {
            _client = client ?? throw new ArgumentNullException(nameof(client));
            _toCreate = toCreate ?? throw new ArgumentNullException(nameof(toCreate));
            _applyAddToUi = applyAddToUi ?? throw new ArgumentNullException(nameof(applyAddToUi));
            _applyRemoveFromUi = applyRemoveFromUi ?? throw new ArgumentNullException(nameof(applyRemoveFromUi));
        }

        public string Name => "Create observatory";

        public void Execute()
        {
            _created = _client.CreateObservatory(_toCreate);
            if (_created != null)
            {
                _applyAddToUi(_created);
            }
        }

        public void Undo()
        {
            if (_created == null) return;
            _client.Delete(_created.Id);
            _applyRemoveFromUi(_created.Id);
        }
    }
}
