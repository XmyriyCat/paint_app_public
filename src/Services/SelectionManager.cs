using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using Paint_App.Models;
using DrawingRectangle = System.Drawing.Rectangle;

namespace Paint_App.Services
{
    /// <summary>
    /// Менеджер выделения: поиск фигуры по точке щелчка, маркеры изменения размеров.
    /// </summary>
    public class SelectionManager
    {
        /// <summary>Размер маркера, пикселей.</summary>
        public const int HandleSize = 7;

        private Point[] handles = new Point[0];

        /// <summary>Выделенная фигура или null.</summary>
        public Shape Selected { get; private set; }

        public event EventHandler SelectionChanged;

        /// <summary>Положения маркеров выделенной фигуры.</summary>
        public Point[] Handles
        {
            get { return handles; }
        }

        /// <summary>
        /// Ищет самую верхнюю фигуру, содержащую точку: список просматривается от конца к началу.
        /// </summary>
        public static Shape HitTest(Document document, Point point)
        {
            for (int i = document.Shapes.Count - 1; i >= 0; i--)
            {
                if (document.Shapes[i].Contains(point))
                {
                    return document.Shapes[i];
                }
            }
            return null;
        }

        public void Select(Shape shape)
        {
            if (!ReferenceEquals(Selected, shape))
            {
                Selected = shape;
                Refresh();
                OnSelectionChanged();
            }
            else
            {
                Refresh();
            }
        }

        public void Clear()
        {
            Select(null);
        }

        /// <summary>Пересчитывает положения маркеров после изменения фигуры.</summary>
        public void Refresh()
        {
            handles = Selected == null ? new Point[0] : Selected.GetHandles();
        }

        /// <summary>Номер маркера под точкой или −1.</summary>
        public int HitHandle(Point point)
        {
            for (int i = 0; i < handles.Length; i++)
            {
                if (GetHandleRectangle(handles[i]).Contains(point))
                {
                    return i;
                }
            }
            return -1;
        }

        public static DrawingRectangle GetHandleRectangle(Point center)
        {
            int extra = 2; // небольшой запас, чтобы попасть в маркер было проще
            return new DrawingRectangle(center.X - HandleSize / 2 - extra, center.Y - HandleSize / 2 - extra,
                HandleSize + 2 * extra, HandleSize + 2 * extra);
        }

        /// <summary>
        /// Рисует пунктирную рамку по ограничивающему прямоугольнику и маркеры 7×7.
        /// </summary>
        public void DrawSelection(Graphics g)
        {
            if (Selected == null)
            {
                return;
            }
            DrawingRectangle frame = Selected.GetPaintBounds();
            frame.Inflate(2, 2);
            using (var pen = new Pen(Color.FromArgb(0, 120, 215), 1) { DashStyle = DashStyle.Dash })
            {
                if (Selected.Type != ShapeType.Line)
                {
                    g.DrawRectangle(pen, frame);
                }
            }
            using (var brush = new SolidBrush(Color.White))
            using (var pen = new Pen(Color.FromArgb(0, 120, 215), 1))
            {
                foreach (Point p in handles)
                {
                    var r = new DrawingRectangle(p.X - HandleSize / 2, p.Y - HandleSize / 2, HandleSize - 1, HandleSize - 1);
                    g.FillRectangle(brush, r);
                    g.DrawRectangle(pen, r);
                }
            }
        }

        public DrawingRectangle GetSelectionArea()
        {
            if (Selected == null)
            {
                return DrawingRectangle.Empty;
            }
            DrawingRectangle area = Selected.GetPaintBounds();
            area.Inflate(HandleSize + 4, HandleSize + 4);
            return area;
        }

        private void OnSelectionChanged()
        {
            EventHandler handler = SelectionChanged;
            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }
    }
}
