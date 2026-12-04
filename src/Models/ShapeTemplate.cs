using System;
using System.Collections.Generic;
using System.Drawing;

namespace Paint_App.Models
{
    /// <summary>
    /// Шаблон фигуры: тип, название, пиктограмма и параметры по умолчанию.
    /// Метод CreateShape («фабричный метод») создаёт экземпляр нужного наследника Shape.
    /// </summary>
    public class ShapeTemplate
    {
        public const int DefaultStrokeWidthValue = 2;

        public ShapeTemplate(ShapeType type, string name, Size defaultSize, Image icon)
        {
            Type = type;
            Name = name;
            DefaultSize = defaultSize;
            Icon = icon;
            DefaultStrokeWidth = DefaultStrokeWidthValue;
        }

        public ShapeType Type { get; private set; }

        public string Name { get; private set; }

        public Image Icon { get; private set; }

        /// <summary>
        /// Размер по умолчанию: линия – длина 100 (по горизонтали), круг – диаметр 100 (r = 50),
        /// квадрат – сторона 100, прямоугольник – 160×100.
        /// </summary>
        public Size DefaultSize { get; private set; }

        public int DefaultStrokeWidth { get; private set; }

        /// <summary>Имена параметров фигуры в порядке вывода в окнах ввода.</summary>
        public IList<string> ParameterNames
        {
            get { return GetParameterNames(Type); }
        }

        public static IList<string> GetParameterNames(ShapeType type)
        {
            switch (type)
            {
                case ShapeType.Line: return new[] { "X1", "Y1", "X2", "Y2" };
                case ShapeType.Circle: return new[] { "Xc", "Yc", "Radius" };
                case ShapeType.Square: return new[] { "Xc", "Yc", "Side" };
                default: return new[] { "X", "Y", "Width", "Height" };
            }
        }

        /// <summary>Подписи параметров для пользовательского интерфейса.</summary>
        public static string GetCaption(string parameter)
        {
            switch (parameter)
            {
                case "X1": return "X начала";
                case "Y1": return "Y начала";
                case "X2": return "X конца";
                case "Y2": return "Y конца";
                case "Xc": return "X центра";
                case "Yc": return "Y центра";
                case "Radius": return "Радиус";
                case "Side": return "Сторона";
                case "X": return "X угла";
                case "Y": return "Y угла";
                case "Width": return "Ширина";
                case "Height": return "Высота";
                case "StrokeWidth": return "Толщина линии";
                default: return parameter;
            }
        }

        /// <summary>
        /// Создаёт фигуру по опорной точке (начальная точка линии и прямоугольника,
        /// центр круга и квадрата), размерам и текущим цветам.
        /// </summary>
        public Shape CreateShape(Point anchor, Size size, Color stroke, Color fill, int strokeWidth)
        {
            Shape shape;
            switch (Type)
            {
                case ShapeType.Line:
                    shape = new Line(anchor, new Point(anchor.X + size.Width, anchor.Y + size.Height));
                    break;
                case ShapeType.Circle:
                    shape = new Circle(anchor, size.Width / 2);
                    break;
                case ShapeType.Square:
                    shape = new Square(anchor, size.Width);
                    break;
                default:
                    shape = new Rectangle(anchor, size.Width, size.Height);
                    break;
            }
            shape.StrokeColor = stroke;
            shape.FillColor = Type == ShapeType.Line ? Color.Empty : fill;
            shape.StrokeWidth = strokeWidth;
            return shape;
        }

        /// <summary>Создаёт фигуру с параметрами по умолчанию (построение щелчком мыши).</summary>
        public Shape CreateDefault(Point anchor, Color stroke, Color fill, int strokeWidth)
        {
            Size size = Type == ShapeType.Line ? new Size(DefaultSize.Width, 0) : DefaultSize;
            return CreateShape(anchor, size, stroke, fill, strokeWidth);
        }

        /// <summary>
        /// Создаёт фигуру по опорной точке p0 и текущему положению курсора p (протягивание мыши).
        /// </summary>
        public Shape CreateFromDrag(Point p0, Point p, Color stroke, Color fill, int strokeWidth)
        {
            Shape shape;
            switch (Type)
            {
                case ShapeType.Line:
                    shape = new Line(p0, p);
                    break;
                case ShapeType.Circle:
                    int dx = p.X - p0.X, dy = p.Y - p0.Y;
                    shape = new Circle(p0, (int)Math.Round(Math.Sqrt(dx * dx + dy * dy)));
                    break;
                case ShapeType.Square:
                    shape = new Square(p0, 2 * Math.Max(Math.Abs(p.X - p0.X), Math.Abs(p.Y - p0.Y)));
                    break;
                default:
                    shape = new Rectangle(new Point(Math.Min(p0.X, p.X), Math.Min(p0.Y, p.Y)),
                        Math.Abs(p.X - p0.X), Math.Abs(p.Y - p0.Y));
                    break;
            }
            shape.StrokeColor = stroke;
            shape.FillColor = Type == ShapeType.Line ? Color.Empty : fill;
            shape.StrokeWidth = strokeWidth;
            return shape;
        }

        /// <summary>Создаёт фигуру по значениям параметров, введённым пользователем.</summary>
        public Shape CreateFromParameters(IDictionary<string, int> parameters, Color stroke, Color fill, int strokeWidth)
        {
            Shape shape = CreateDefault(Point.Empty, stroke, fill, strokeWidth);
            shape.SetParameters(parameters);
            return shape;
        }
    }
}
