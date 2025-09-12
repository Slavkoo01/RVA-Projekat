using System;
using System.Collections.Generic;

namespace Client.ViewModel.Commands
{
    public class CommandManager
    {
        private readonly Stack<IAppCommand> _undo = new();
        private readonly Stack<IAppCommand> _redo = new();

        /// <summary>Posmatračke prijave za promenu stanja (CanUndo/CanRedo).</summary>
        public event Action? StateChanged;

        public void ExecuteCommand(IAppCommand cmd)
        {
            if (cmd == null) return;
            cmd.Execute();
            _undo.Push(cmd);
            _redo.Clear();
            StateChanged?.Invoke();
        }

        public void Undo()
        {
            if (_undo.Count == 0) return;
            var cmd = _undo.Pop();
            cmd.Undo();
            _redo.Push(cmd);
            StateChanged?.Invoke();
        }

        public void Redo()
        {
            if (_redo.Count == 0) return;
            var cmd = _redo.Pop();
            cmd.Execute();
            _undo.Push(cmd);
            StateChanged?.Invoke();
        }

        public bool CanUndo => _undo.Count > 0;
        public bool CanRedo => _redo.Count > 0;

        public void Clear()
        {
            _undo.Clear();
            _redo.Clear();
            StateChanged?.Invoke();
        }
    }
}
