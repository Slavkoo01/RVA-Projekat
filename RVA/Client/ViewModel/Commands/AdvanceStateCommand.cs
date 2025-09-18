using Client.Services;
using Common.Dtos;

namespace Client.ViewModel.Commands
{
    public class AdvanceStateCommand : IAppCommand
    {
        private readonly Guid _id;
        private readonly ObservatoryClient _client;
        private readonly Action<ObservatoryDto> _applyResult;
        private readonly Action<ObservatoryDto> _applyUndo;

        private ObservatoryDto _before;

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
            _before = _client.GetAll().FirstOrDefault(o => o.Id == _id);
            var updated = _client.AdvanceState(_id);
            if (updated != null) _applyResult(updated);
        }

        public void Undo()
        {
            if (_before == null) return;
            var restored = _client.Update(_before);
            if (restored != null) _applyUndo(restored);
        }
    }
}
