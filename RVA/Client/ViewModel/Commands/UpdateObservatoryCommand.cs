using Client.Services;
using Client.ViewModels;
using Common.Dtos;

namespace Client.ViewModel.Commands
{
    public class UpdateObservatoryCommand : IAppCommand
    {
        private readonly ObservatoryClient _client;
        private readonly ObservatoryDto _before;
        private readonly ObservatoryDto _after;
        private readonly Action<ObservatoryDto> _applyAfterToUi;
        private readonly Action<ObservatoryDto> _applyBeforeToUi;

        public UpdateObservatoryCommand(ObservatoryClient client,
                                        ObservatoryDto before,
                                        ObservatoryDto after,
                                        Action<ObservatoryDto> applyAfterToUi,
                                        Action<ObservatoryDto> applyBeforeToUi)
        {
            _client = client ?? throw new ArgumentNullException(nameof(client));
            _before = before ?? throw new ArgumentNullException(nameof(before));
            _after = after ?? throw new ArgumentNullException(nameof(after));
            _applyAfterToUi = applyAfterToUi ?? throw new ArgumentNullException(nameof(applyAfterToUi));
            _applyBeforeToUi = applyBeforeToUi ?? throw new ArgumentNullException(nameof(applyBeforeToUi));
        }

        public string Name => "Update observatory";

        public void Execute()
        {
            var res = _client.Update(_after);
            if (res != null) _applyAfterToUi(res);
        }

        public void Undo()
        {
            var res = _client.Update(_before);
            if (res != null) _applyBeforeToUi(res);
        }
    }
}