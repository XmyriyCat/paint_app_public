using System;
using System.Collections.Generic;
using System.Drawing;
using Paint_App.Services;
using DrawingRectangle = System.Drawing.Rectangle;

namespace Paint_App.Models
{
    /// <summary>
    /// Линия – отрезок, заданный начальной (x1, y1) и конечной (x2, y2) точками.
    /// </summary>
    public class Line : Shape
    {
        /// <summary>Минимальный допуск попадания в линию, пикселей.</summary>
        public const int MinHitTolerance = 3;

        public Line(Point start, Point end)
        {
            Start = start;
            End = end;
        }

        public Point Start { get; set; }

        public Point End { get; set; }

        public override ShapeType Type
        {
            get { return ShapeType.Line; }
        }

        public override void Draw(Graphics g)
        {
            using (var pen = new Pen(StrokeColor, StrokeWidth))
            {
                g.DrawLine(pen, Start, End);
            }
        }

        public override DrawingRectangle GetBounds()
        {
            int left = Math.Min(Start.X, End.X);
            int top = Math.Min(Start.Y, End.Y);
            return new DrawingRectangle(left, top, Math.Abs(End.X - Start.X), Math.Abs(End.Y - Start.Y));
        }

        /// <summary>
        /// Расстояние от точки до отрезка (формулы 6.2, 6.3) не больше допуска
        /// ε = max(половина толщины линии, 3 пикселя).
        /// </summary>
        public override bool Contains(Point point)
        {
            double eps = Math.Max(Tolerance, MinHitTolerance);
            return DistanceToSegment(point, Start, End) <= eps;
        }

        public static double DistanceToSegment(Point p, Point a, Point b)
        {
            double dx = b.X - a.X;
            double dy = b.Y - a.Y;
            double lengthSquared = dx * dx + dy * dy;
            double t = lengthSquared == 0 ? 0 : ((p.X - a.X) * dx + (p.Y - a.Y) * dy) / lengthSquared;
            double tau = Math.Min(Math.Max(t, 0), 1);
            double x = a.X + tau * dx;
            double y = a.Y + tau * dy;
            return Math.Sqrt((p.X - x) * (p.X - x) + (p.Y - y) * (p.Y - y));
        }

        public override void Validate(ValidationResult result)
        {
            if (Start == End)
            {
                result.Add("X2", "Начальная и конечная точки линии не должны совпадать");
            }
        }

        public override Shape Clone()
        {
            return CopyStyleTo(new Line(Start, End));
        }

        public override void MoveBy(int dx, int dy)
        {
            Start = new Point(Start.X + dx, Start.Y + dy);
            End = new Point(End.X + dx, End.Y + dy);
        }

        public override Point[] GetHandles()
        {
            return new[] { Start, End };
        }

        /// <summary>Перемещаемый конец следует за курсором, второй остаётся на месте.</summary>
        public override void MoveHandle(int index, Point point)
        {
            if (index == 0)
            {
                Start = point;
            }
            else
            {
                End = point;
            }
        }

        public override Dictionary<string, int> GetParameters()
        {
            return new Dictionary<string, int>
            {
                { "X1", Start.X }, { "Y1", Start.Y }, { "X2", End.X }, { "Y2", End.Y }
            };
        }

        public override void SetParameters(IDictionary<string, int> parameters)
        {
            Start = new Point(Get(parameters, "X1", Start.X), Get(parameters, "Y1", Start.Y));
            End = new Point(Get(parameters, "X2", End.X), Get(parameters, "Y2", End.Y));
        }
    }
}
