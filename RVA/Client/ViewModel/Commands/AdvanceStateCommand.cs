using Client.Services;
using Common.Dtos;

namespace Client.ViewModel.Commands
{
    public class AdvanceStateCommand : IAppCommand
    {
        private readonly Guid _id;
        private readonly ObservatoryClient _client; // ili interfejs IObservatoryService
        private readonly Action<ObservatoryDto> _applyResult;   // kako VM treba primeniti rezultat
        private readonly Action<ObservatoryDto> _applyUndo;     // kako VM treba vratiti stare podatke

        private ObservatoryDto _before; // čuvamo za undo

        public AdvanceStateCommand(Guid id,
                                   ObservatoryClient client,
                                   Action<ObservatoryDto> applyResult,
                                   Action<ObservatoryDto> applyUndo)
        {
            _id = id;
            _client = client ?? throw new ArgumentNullException(nameof(client));
            _applyResult = applyResult ?? throw new ArgumentNullException(nameof(applyResult));
            _applyUndo = applyUndo ?? throw new ArgumentNullException(nameof(applyUndo));
        }

        public string Name => "Advance observatory state";

        public void Execute()
        {
            // preuzmi trenutni obs (server ili lokalno)
            _before = _client.GetAll().FirstOrDefault(o => o.Id == _id); // jednostavan snapshot
            var updated = _client.AdvanceState(_id); // poziv serveru
            if (updated != null) _applyResult(updated);
        }

        public void Undo()
        {
            if (_before == null) return;
            // vratimo stanje na serveru (pretpostavka da Update radi restore)
            var restored = _client.Update(_before);
            if (restored != null) _applyUndo(restored);
        }
    }
}
