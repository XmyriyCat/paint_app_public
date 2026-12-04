using System;
using System.Collections.Generic;
using System.Linq;
using Paint_App.Commands;

namespace Paint_App.Services
{
    /// <summary>
    /// История действий: стеки отмены и повтора. Хранит не более 100 последних операций.
    /// </summary>
    public class HistoryManager
    {
        public const int MaxUndoCount = 100;

        private Stack<ICommand> undoStack = new Stack<ICommand>();
        private readonly Stack<ICommand> redoStack = new Stack<ICommand>();

        /// <summary>Вызывается при изменении состава стеков.</summary>
        public event EventHandler Changed;

        public bool CanUndo
        {
            get { return undoStack.Count > 0; }
        }

        public bool CanRedo
        {
            get { return redoStack.Count > 0; }
        }

        public int UndoCount
        {
            get { return undoStack.Count; }
        }

        /// <summary>Выполняет команду, помещает её в стек отмены и очищает стек повтора.</summary>
        public void Execute(ICommand command)
        {
            command.Execute();
            undoStack.Push(command);
            redoStack.Clear();
            if (undoStack.Count > MaxUndoCount)
            {
                // самая старая команда находится на дне стека – отбрасываем её
                undoStack = new Stack<ICommand>(undoStack.Take(MaxUndoCount).Reverse());
            }
            OnChanged();
        }

        public ICommand Undo()
        {
            if (!CanUndo)
            {
                return null;
            }
            ICommand command = undoStack.Pop();
            command.Undo();
            redoStack.Push(command);
            OnChanged();
            return command;
        }

        public ICommand Redo()
        {
            if (!CanRedo)
            {
                return null;
            }
            ICommand command = redoStack.Pop();
            command.Execute();
            undoStack.Push(command);
            OnChanged();
            return command;
        }

        public void Reset()
        {
            undoStack.Clear();
            redoStack.Clear();
            OnChanged();
        }

        private void OnChanged()
        {
            EventHandler handler = Changed;
            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }
    }
}
