namespace Client.ViewModel.Commands
{
    public interface IAppCommand
    {
        string Name { get; }
        void Execute();
        void Undo();
    }
}
