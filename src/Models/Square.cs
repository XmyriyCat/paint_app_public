using System;
using System.Collections.Generic;
using System.Drawing;
using Paint_App.Services;
using DrawingRectangle = System.Drawing.Rectangle;

namespace Paint_App.Models
{
    /// <summary>
    /// Квадрат, заданный центром (xc, yc) и длиной стороны a; стороны параллельны осям.
    /// </summary>
    public class Square : Shape
    {
        public const int MinSide = 2;
        public const int MaxSide = 600;

        public Square(Point center, int side)
        {
            Center = center;
            Side = side;
        }

        public Point Center { get; set; }

        public int Side { get; set; }

        public override ShapeType Type
        {
            get { return ShapeType.Square; }
        }

        public override void Draw(Graphics g)
        {
            DrawingRectangle b = GetBounds();
            DrawClosed(g, brush => g.FillRectangle(brush, b), pen => g.DrawRectangle(pen, b));
        }

        public override DrawingRectangle GetBounds()
        {
            return new DrawingRectangle(Center.X - Side / 2, Center.Y - Side / 2, Side, Side);
        }

        public override bool Contains(Point point)
        {
            DrawingRectangle b = GetBounds();
            b.Inflate(Tolerance, Tolerance);
            return b.Contains(point);
        }

        public override void Validate(ValidationResult result)
        {
            if (Side < MinSide || Side > MaxSide)
            {
                result.Add("Side", "Сторона квадрата должна быть от 2 до 600 пикселей");
            }
        }

        public override Shape Clone()
        {
            return CopyStyleTo(new Square(Center, Side));
        }

        public override void MoveBy(int dx, int dy)
        {
            Center = new Point(Center.X + dx, Center.Y + dy);
        }

        public override Point[] GetHandles()
        {
            return CornerHandles();
        }

        /// <summary>Формула 6.4: a′ = 2·max(|x − xc|, |y − yc|).</summary>
        public override void MoveHandle(int index, Point point)
        {
            Side = Math.Max(MinSide, 2 * Math.Max(Math.Abs(point.X - Center.X), Math.Abs(point.Y - Center.Y)));
        }

        public override Dictionary<string, int> GetParameters()
        {
            return new Dictionary<string, int> { { "Xc", Center.X }, { "Yc", Center.Y }, { "Side", Side } };
        }

        public override void SetParameters(IDictionary<string, int> parameters)
        {
            Center = new Point(Get(parameters, "Xc", Center.X), Get(parameters, "Yc", Center.Y));
            Side = Get(parameters, "Side", Side);
        }
    }
}
