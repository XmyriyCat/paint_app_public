using System.Drawing;
using System.Drawing.Drawing2D;
using Paint_App.Models;

namespace Paint_App.Infrastructure
{
    /// <summary>
    /// Формирует растровое изображение документа: белый фон и все фигуры в порядке списка.
    /// Рамка выделения и контур строящейся фигуры в изображение не попадают.
    /// </summary>
    public class ImageRenderer
    {
        public Bitmap Render(Document document)
        {
            var bitmap = new Bitmap(document.CanvasSize.Width, document.CanvasSize.Height);
            using (Graphics g = Graphics.FromImage(bitmap))
            {
                DrawShapes(g, document);
            }
            return bitmap;
        }

        /// <summary>Заливает поверхность белым и рисует фигуры документа.</summary>
        public static void DrawShapes(Graphics g, Document document)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);
            foreach (Shape shape in document.Shapes)
            {
                shape.Draw(g);
            }
        }
    }
}
