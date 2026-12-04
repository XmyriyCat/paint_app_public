using Paint_App.Models;
using DrawingRectangle = System.Drawing.Rectangle;

namespace Paint_App.Commands
{
    /// <summary>
    /// Изменение размеров, положения или толщины линии фигуры:
    /// хранит копии фигуры до и после изменения.
    /// </summary>
    public class ResizeShapeCommand : ICommand
    {
        private readonly Document document;
        private readonly Shape shape;
        private readonly Shape before;
        private readonly Shape after;

        public ResizeShapeCommand(Document document, Shape shape, Shape before, Shape after)
        {
            this.document = document;
            this.shape = shape;
            this.before = before.Clone();
            this.after = after.Clone();
        }

        public string Name
        {
            get { return "Изменение размеров фигуры"; }
        }

        public void Execute()
        {
            Apply(after);
        }

        public void Undo()
        {
            Apply(before);
        }

        private void Apply(Shape state)
        {
            DrawingRectangle oldArea = shape.GetPaintBounds();
            shape.Assign(state);
            document.NotifyShapeChanged(DrawingRectangle.Union(oldArea, shape.GetPaintBounds()));
        }
    }
}
