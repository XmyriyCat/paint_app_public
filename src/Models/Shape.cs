using System;
using System.Collections.Generic;
using System.Drawing;
using Paint_App.Services;
using DrawingRectangle = System.Drawing.Rectangle;

namespace Paint_App.Models
{
    /// <summary>
    /// Базовый класс плоской геометрической фигуры: цвета, толщина линии
    /// и общий интерфейс отрисовки, проверки и попадания точки.
    /// </summary>
    public abstract class Shape
    {
        public const int MinStrokeWidth = 1;
        public const int MaxStrokeWidth = 20;

        private int strokeWidth = 2;

        /// <summary>Цвет контура.</summary>
        public Color StrokeColor { get; set; } = Color.Black;

        /// <summary>Цвет заливки; Color.Empty – фигура без заливки.</summary>
        public Color FillColor { get; set; } = Color.Empty;

        /// <summary>Толщина линии от 1 до 20 пикселей.</summary>
        public int StrokeWidth
        {
            get { return strokeWidth; }
            set
            {
                if (value < MinStrokeWidth || value > MaxStrokeWidth)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), "Толщина линии должна быть от 1 до 20 пикселей");
                }
                strokeWidth = value;
            }
        }

        /// <summary>Тип фигуры.</summary>
        public abstract ShapeType Type { get; }

        /// <summary>Рисует фигуру на поверхности Graphics.</summary>
        public abstract void Draw(Graphics g);

        /// <summary>Ограничивающий прямоугольник фигуры (без учёта толщины линии).</summary>
        public abstract DrawingRectangle GetBounds();

        /// <summary>Проверяет попадание точки в фигуру с допуском на толщину линии.</summary>
        public abstract bool Contains(Point point);

        /// <summary>Проверяет собственные параметры фигуры (диапазоны, вырожденность).</summary>
        public abstract void Validate(ValidationResult result);

        /// <summary>Создаёт независимую копию фигуры.</summary>
        public abstract Shape Clone();

        /// <summary>Сдвигает фигуру на (dx, dy).</summary>
        public abstract void MoveBy(int dx, int dy);

        /// <summary>Положения маркеров изменения размеров.</summary>
        public abstract Point[] GetHandles();

        /// <summary>Изменяет фигуру перетаскиванием маркера с номером index в точку point.</summary>
        public abstract void MoveHandle(int index, Point point);

        /// <summary>Параметры фигуры (координаты и размеры) по именам.</summary>
        public abstract Dictionary<string, int> GetParameters();

        /// <summary>Устанавливает параметры фигуры по именам.</summary>
        public abstract void SetParameters(IDictionary<string, int> parameters);

        /// <summary>Допуск попадания: половина толщины линии.</summary>
        protected int Tolerance
        {
            get { return Math.Max(1, (StrokeWidth + 1) / 2); }
        }

        /// <summary>Ограничивающий прямоугольник, расширенный на половину толщины линии.</summary>
        public DrawingRectangle GetPaintBounds()
        {
            DrawingRectangle bounds = GetBounds();
            int half = (StrokeWidth + 1) / 2;
            bounds.Inflate(half, half);
            return bounds;
        }

        /// <summary>Копирует цвета, толщину и геометрию из другой фигуры того же типа.</summary>
        public void Assign(Shape source)
        {
            if (source == null || source.Type != Type)
            {
                throw new ArgumentException("Фигура другого типа", nameof(source));
            }
            StrokeColor = source.StrokeColor;
            FillColor = source.FillColor;
            StrokeWidth = source.StrokeWidth;
            SetParameters(source.GetParameters());
        }

        /// <summary>Копирует общие свойства в копию фигуры.</summary>
        protected T CopyStyleTo<T>(T copy) where T : Shape
        {
            copy.StrokeColor = StrokeColor;
            copy.FillColor = FillColor;
            copy.StrokeWidth = StrokeWidth;
            return copy;
        }

        /// <summary>Рисует замкнутую фигуру: сначала заливку, затем контур.</summary>
        protected void DrawClosed(Graphics g, Action<Brush> fill, Action<Pen> outline)
        {
            if (!FillColor.IsEmpty)
            {
                using (var brush = new SolidBrush(FillColor))
                {
                    fill(brush);
                }
            }
            using (var pen = new Pen(StrokeColor, StrokeWidth))
            {
                outline(pen);
            }
        }

        /// <summary>Маркеры по углам ограничивающего прямоугольника.</summary>
        protected Point[] CornerHandles()
        {
            DrawingRectangle b = GetBounds();
            return new[]
            {
                new Point(b.Left, b.Top),
                new Point(b.Right, b.Top),
                new Point(b.Right, b.Bottom),
                new Point(b.Left, b.Bottom)
            };
        }

        protected static int Get(IDictionary<string, int> parameters, string name, int current)
        {
            int value;
            return parameters.TryGetValue(name, out value) ? value : current;
        }
    }
}
