using Paint_App.Models;

namespace Paint_App.Commands
{
    /// <summary>Добавление фигуры в конец списка фигур документа.</summary>
    public class AddShapeCommand : ICommand
    {
        private readonly Document document;
        private readonly Shape shape;

        public AddShapeCommand(Document document, Shape shape)
        {
            this.document = document;
            this.shape = shape;
        }

        public string Name
        {
            get { return "Создание фигуры"; }
        }

        public Shape Shape
        {
            get { return shape; }
        }

        public void Execute()
        {
            document.Add(shape);
        }

        public void Undo()
        {
            document.Remove(shape);
        }
    }
}
