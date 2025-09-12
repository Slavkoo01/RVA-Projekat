using Client.Services;
using Common.Dtos;

namespace Client.ViewModel.Commands
{
    public class DeleteObservatoryCommand : IAppCommand
    {
        private readonly ObservatoryClient _client;
        private readonly Guid _idToDelete;
        private readonly ObservatoryDto _backupDto; // snapshot so we can recreate on undo
        private readonly Action<Guid> _applyRemoveFromUi;
        private readonly Action<ObservatoryDto> _applyRestoreToUi;

        public DeleteObservatoryCommand(ObservatoryClient client,
                                        Guid idToDelete,
                                        ObservatoryDto backupDto,
                                        Action<Guid> applyRemoveFromUi,
                                        Action<ObservatoryDto> applyRestoreToUi)
        {
            _client = client ?? throw new ArgumentNullException(nameof(client));
            _idToDelete = idToDelete;
            _backupDto = backupDto ?? throw new ArgumentNullException(nameof(backupDto));
            _applyRemoveFromUi = applyRemoveFromUi ?? throw new ArgumentNullException(nameof(applyRemoveFromUi));
            _applyRestoreToUi = applyRestoreToUi ?? throw new ArgumentNullException(nameof(applyRestoreToUi));
        }

        public string Name => "Delete observatory";

        public void Execute()
        {
            _client.Delete(_idToDelete);
            _applyRemoveFromUi(_idToDelete);
        }

        public void Undo()
        {
            var recreated = _client.CreateObservatory(_backupDto);
            if (recreated != null)
            {
                _applyRestoreToUi(recreated);
            }
        }
    }
}
