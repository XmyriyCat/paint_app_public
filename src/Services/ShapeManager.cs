using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using Paint_App.Models;

namespace Paint_App.Services
{
    /// <summary>
    /// Менеджер шаблонов фигур: создаёт список шаблонов при запуске программы.
    /// </summary>
    public class ShapeManager
    {
        private readonly List<ShapeTemplate> templates = new List<ShapeTemplate>();
        private readonly Dictionary<ShapeType, ShapeTemplate> byType = new Dictionary<ShapeType, ShapeTemplate>();

        public ShapeManager()
        {
            Register(new ShapeTemplate(ShapeType.Line, "Линия", new Size(100, 0), CreateIcon(ShapeType.Line)));
            Register(new ShapeTemplate(ShapeType.Circle, "Круг", new Size(100, 100), CreateIcon(ShapeType.Circle)));
            Register(new ShapeTemplate(ShapeType.Square, "Квадрат", new Size(100, 100), CreateIcon(ShapeType.Square)));
            Register(new ShapeTemplate(ShapeType.Rectangle, "Прямоугольник", new Size(160, 100), CreateIcon(ShapeType.Rectangle)));
        }

        /// <summary>Список шаблонов в порядке кнопок панели инструментов.</summary>
        public IList<ShapeTemplate> Templates
        {
            get { return templates.AsReadOnly(); }
        }

        public ShapeTemplate Get(ShapeType type)
        {
            return byType[type];
        }

        private void Register(ShapeTemplate template)
        {
            templates.Add(template);
            byType[template.Type] = template;
        }

        /// <summary>Пиктограмма 24×24 для кнопки шаблона.</summary>
        private static Image CreateIcon(ShapeType type)
        {
            var bitmap = new Bitmap(24, 24);
            using (Graphics g = Graphics.FromImage(bitmap))
            using (var pen = new Pen(Color.Black, 2))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                switch (type)
                {
                    case ShapeType.Line:
                        g.DrawLine(pen, 3, 20, 21, 4);
                        break;
                    case ShapeType.Circle:
                        g.DrawEllipse(pen, 3, 3, 18, 18);
                        break;
                    case ShapeType.Square:
                        g.DrawRectangle(pen, 4, 4, 16, 16);
                        break;
                    default:
                        g.DrawRectangle(pen, 2, 6, 20, 12);
                        break;
                }
            }
            return bitmap;
        }
    }
}
