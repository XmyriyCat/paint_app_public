using System;
using System.Collections.Generic;
using System.Drawing;
using Paint_App.Services;
using DrawingRectangle = System.Drawing.Rectangle;

namespace Paint_App.Models
{
    /// <summary>
    /// Прямоугольник: начальная точка (x, y) – левый верхний угол, ширина w и высота h.
    /// </summary>
    public class Rectangle : Shape
    {
        public const int MinSize = 2;
        public const int MaxWidth = 1000;
        public const int MaxHeight = 600;

        public Rectangle(Point location, int width, int height)
        {
            Location = location;
            Width = width;
            Height = height;
        }

        public Point Location { get; set; }

        public int Width { get; set; }

        public int Height { get; set; }

        public override ShapeType Type
        {
            get { return ShapeType.Rectangle; }
        }

        public override void Draw(Graphics g)
        {
            DrawingRectangle b = GetBounds();
            DrawClosed(g, brush => g.FillRectangle(brush, b), pen => g.DrawRectangle(pen, b));
        }

        public override DrawingRectangle GetBounds()
        {
            return new DrawingRectangle(Location.X, Location.Y, Width, Height);
        }

        public override bool Contains(Point point)
        {
            DrawingRectangle b = GetBounds();
            b.Inflate(Tolerance, Tolerance);
            return b.Contains(point);
        }

        public override void Validate(ValidationResult result)
        {
            if (Width < MinSize || Width > MaxWidth)
            {
                result.Add("Width", "Ширина должна быть от 2 до 1000 пикселей");
            }
            if (Height < MinSize || Height > MaxHeight)
            {
                result.Add("Height", "Высота должна быть от 2 до 600 пикселей");
            }
        }

        public override Shape Clone()
        {
            return CopyStyleTo(new Rectangle(Location, Width, Height));
        }

        public override void MoveBy(int dx, int dy)
        {
            Location = new Point(Location.X + dx, Location.Y + dy);
        }

        public override Point[] GetHandles()
        {
            return CornerHandles();
        }

        /// <summary>Противоположный угол остаётся на месте.</summary>
        public override void MoveHandle(int index, Point point)
        {
            Point[] corners = CornerHandles();
            Point opposite = corners[(index + 2) % 4];
            Location = new Point(Math.Min(opposite.X, point.X), Math.Min(opposite.Y, point.Y));
            Width = Math.Max(MinSize, Math.Abs(point.X - opposite.X));
            Height = Math.Max(MinSize, Math.Abs(point.Y - opposite.Y));
        }

        public override Dictionary<string, int> GetParameters()
        {
            return new Dictionary<string, int>
            {
                { "X", Location.X }, { "Y", Location.Y }, { "Width", Width }, { "Height", Height }
            };
        }

        public override void SetParameters(IDictionary<string, int> parameters)
        {
            Location = new Point(Get(parameters, "X", Location.X), Get(parameters, "Y", Location.Y));
            Width = Get(parameters, "Width", Width);
            Height = Get(parameters, "Height", Height);
        }
    }
}
