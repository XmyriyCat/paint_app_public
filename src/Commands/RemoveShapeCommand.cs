using Paint_App.Models;

namespace Paint_App.Commands
{
    /// <summary>
    /// Удаление фигуры. Запоминает индекс, чтобы отмена вернула фигуру на прежнее место в списке.
    /// </summary>
    public class RemoveShapeCommand : ICommand
    {
        private readonly Document document;
        private readonly Shape shape;
        private int index = -1;

        public RemoveShapeCommand(Document document, Shape shape)
        {
            this.document = document;
            this.shape = shape;
        }

        public string Name
        {
            get { return "Удаление фигуры"; }
        }

        public void Execute()
        {
            index = document.IndexOf(shape);
            document.Remove(shape);
        }

        public void Undo()
        {
            if (index >= 0)
            {
                document.Insert(index, shape);
            }
        }
    }
}
