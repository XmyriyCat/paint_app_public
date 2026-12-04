using System.Collections.Generic;
using Paint_App.Models;

namespace Paint_App.Commands
{
    /// <summary>Полная очистка рабочей области; копия списка фигур хранится для отмены.</summary>
    public class ClearCommand : ICommand
    {
        private readonly Document document;
        private readonly List<Shape> removed = new List<Shape>();

        public ClearCommand(Document document)
        {
            this.document = document;
        }

        public string Name
        {
            get { return "Очистка рабочей области"; }
        }

        public void Execute()
        {
            removed.Clear();
            removed.AddRange(document.Shapes);
            document.Clear();
        }

        public void Undo()
        {
            document.AddRange(removed);
        }
    }
}
