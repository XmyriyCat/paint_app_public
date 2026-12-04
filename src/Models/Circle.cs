using System;
using System.Collections.Generic;
using System.Drawing;
using Paint_App.Services;
using DrawingRectangle = System.Drawing.Rectangle;

namespace Paint_App.Models
{
    /// <summary>
    /// Круг, заданный центром (xc, yc) и радиусом r.
    /// </summary>
    public class Circle : Shape
    {
        public const int MinRadius = 1;
        public const int MaxRadius = 300;

        public Circle(Point center, int radius)
        {
            Center = center;
            Radius = radius;
        }

        public Point Center { get; set; }

        public int Radius { get; set; }

        public override ShapeType Type
        {
            get { return ShapeType.Circle; }
        }

        public override void Draw(Graphics g)
        {
            DrawingRectangle b = GetBounds();
            DrawClosed(g, brush => g.FillEllipse(brush, b), pen => g.DrawEllipse(pen, b));
        }

        public override DrawingRectangle GetBounds()
        {
            return new DrawingRectangle(Center.X - Radius, Center.Y - Radius, 2 * Radius, 2 * Radius);
        }

        /// <summary>Формула 6.1: (x − xc)² + (y − yc)² ≤ (r + δ)².</summary>
        public override bool Contains(Point point)
        {
            double dx = point.X - Center.X;
            double dy = point.Y - Center.Y;
            double limit = Radius + Tolerance;
            return dx * dx + dy * dy <= limit * limit;
        }

        public override void Validate(ValidationResult result)
        {
            if (Radius < MinRadius || Radius > MaxRadius)
            {
                result.Add("Radius", "Радиус должен быть от 1 до 300 пикселей");
            }
        }

        public override Shape Clone()
        {
            return CopyStyleTo(new Circle(Center, Radius));
        }

        public override void MoveBy(int dx, int dy)
        {
            Center = new Point(Center.X + dx, Center.Y + dy);
        }

        public override Point[] GetHandles()
        {
            return CornerHandles();
        }

        /// <summary>Центр на месте, радиус – наибольшее из смещений курсора от центра по осям.</summary>
        public override void MoveHandle(int index, Point point)
        {
            Radius = Math.Max(MinRadius, Math.Max(Math.Abs(point.X - Center.X), Math.Abs(point.Y - Center.Y)));
        }

        public override Dictionary<string, int> GetParameters()
        {
            return new Dictionary<string, int> { { "Xc", Center.X }, { "Yc", Center.Y }, { "Radius", Radius } };
        }

        public override void SetParameters(IDictionary<string, int> parameters)
        {
            Center = new Point(Get(parameters, "Xc", Center.X), Get(parameters, "Yc", Center.Y));
            Radius = Get(parameters, "Radius", Radius);
        }
    }
}
