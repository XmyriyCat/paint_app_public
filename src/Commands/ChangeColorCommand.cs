using System.Drawing;
using Paint_App.Models;

namespace Paint_App.Commands
{
    /// <summary>Изменение цвета контура или заливки фигуры.</summary>
    public class ChangeColorCommand : ICommand
    {
        private readonly Document document;
        private readonly Shape shape;
        private readonly bool fill;
        private readonly Color newColor;
        private Color oldColor;

        public ChangeColorCommand(Document document, Shape shape, bool fill, Color newColor)
        {
            this.document = document;
            this.shape = shape;
            this.fill = fill;
            this.newColor = newColor;
        }

        public string Name
        {
            get { return fill ? "Изменение цвета заливки" : "Изменение цвета контура"; }
        }

        public void Execute()
        {
            oldColor = fill ? shape.FillColor : shape.StrokeColor;
            Apply(newColor);
        }

        public void Undo()
        {
            Apply(oldColor);
        }

        private void Apply(Color color)
        {
            if (fill)
            {
                shape.FillColor = color;
            }
            else
            {
                shape.StrokeColor = color;
            }
            document.NotifyShapeChanged(shape.GetPaintBounds());
        }
    }
}
