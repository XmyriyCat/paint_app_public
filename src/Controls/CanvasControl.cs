using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Paint_App.Infrastructure;
using Paint_App.Models;
using Paint_App.Services;
using DrawingRectangle = System.Drawing.Rectangle;

namespace Paint_App.Controls
{
    /// <summary>Состояния рабочей области (подраздел 5.3).</summary>
    public enum CanvasState
    {
        Waiting,
        ShapeSelected,
        Building,
        Resizing
    }

    /// <summary>
    /// Рабочая область 1000×600: рисует фигуры документа и преобразует действия мыши
    /// в вызовы фасада DocumentManager.
    /// </summary>
    public class CanvasControl : Control
    {
        private DocumentManager manager;
        private ShapeType? tool;
        private bool buildPressed;
        private Point anchor;
        private Shape preview;
        private Shape before;
        private int handle = -1;
        private bool moving;
        private Point dragStart;

        public CanvasControl()
        {
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint | ControlStyles.Selectable, true);
            Size = Document.DefaultCanvasSize;
            BackColor = Color.White;
            TabStop = true;
        }

        /// <summary>Сообщение для строки состояния (например, причина отказа в создании фигуры).</summary>
        public event EventHandler<StatusEventArgs> StatusMessage;

        /// <summary>Положение курсора на рабочей области.</summary>
        public event EventHandler<StatusEventArgs> CursorMoved;

        /// <summary>Инструмент сменился (после построения фигуры – переход в режим выделения).</summary>
        public event EventHandler ToolChanged;

        /// <summary>Параметры выделенной фигуры изменены мышью.</summary>
        public event EventHandler ShapeEdited;

        public CanvasState State { get; private set; }

        public DocumentManager Manager
        {
            get { return manager; }
            set
            {
                manager = value;
                manager.Document.Changed += OnDocumentChanged;
                manager.Selection.SelectionChanged += delegate { UpdateState(); Invalidate(); };
                Size = manager.Document.CanvasSize;
            }
        }

        /// <summary>Выбранный шаблон фигуры; null – инструмент выделения.</summary>
        public ShapeType? Tool
        {
            get { return tool; }
            set
            {
                CancelOperation();
                tool = value;
                if (tool.HasValue)
                {
                    manager.ClearSelection();
                }
                Cursor = tool.HasValue ? Cursors.Cross : Cursors.Default;
                UpdateState();
                OnToolChanged();
            }
        }

        /// <summary>Отменяет построение или перетаскивание (клавиша Esc).</summary>
        public void CancelOperation()
        {
            if (buildPressed)
            {
                buildPressed = false;
                preview = null;
                Invalidate();
            }
            if (before != null && manager.Selection.Selected != null)
            {
                manager.Selection.Selected.Assign(before);
                manager.Selection.Refresh();
                Invalidate();
            }
            before = null;
            handle = -1;
            moving = false;
            UpdateState();
        }

        private void UpdateState()
        {
            if (manager == null)
            {
                State = CanvasState.Waiting;
            }
            else if (tool.HasValue)
            {
                State = CanvasState.Building;
            }
            else if (handle >= 0)
            {
                State = CanvasState.Resizing;
            }
            else
            {
                State = manager.Selection.Selected != null ? CanvasState.ShapeSelected : CanvasState.Waiting;
            }
        }

        private void OnDocumentChanged(object sender, DocumentChangedEventArgs e)
        {
            if (e.Area.IsEmpty)
            {
                Invalidate();
            }
            else
            {
                DrawingRectangle area = e.Area;
                area.Inflate(SelectionManager.HandleSize + 6, SelectionManager.HandleSize + 6);
                Invalidate(DrawingRectangle.Union(area, manager.Selection.GetSelectionArea()));
            }
        }

        private Point Clamp(Point p)
        {
            return new Point(Math.Max(0, Math.Min(Width - 1, p.X)), Math.Max(0, Math.Min(Height - 1, p.Y)));
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (manager == null)
            {
                e.Graphics.Clear(Color.White);
                return;
            }
            ImageRenderer.DrawShapes(e.Graphics, manager.Document);
            if (preview != null)
            {
                DrawOutline(e.Graphics, preview);
            }
            e.Graphics.SmoothingMode = SmoothingMode.None;
            manager.Selection.DrawSelection(e.Graphics);
        }

        /// <summary>Контур строящейся фигуры пунктирной линией.</summary>
        private static void DrawOutline(Graphics g, Shape shape)
        {
            using (var pen = new Pen(Color.DimGray, 1) { DashStyle = DashStyle.Dash })
            {
                DrawingRectangle b = shape.GetBounds();
                switch (shape.Type)
                {
                    case ShapeType.Line:
                        var line = (Line)shape;
                        g.DrawLine(pen, line.Start, line.End);
                        break;
                    case ShapeType.Circle:
                        g.DrawEllipse(pen, b);
                        break;
                    default:
                        g.DrawRectangle(pen, b);
                        break;
                }
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            Focus();
            if (manager == null || e.Button != MouseButtons.Left)
            {
                return;
            }
            Point p = Clamp(e.Location);
            if (tool.HasValue)
            {
                buildPressed = true;
                anchor = p;
                preview = null;
                return;
            }
            Shape selected = manager.Selection.Selected;
            if (selected != null)
            {
                int h = manager.Selection.HitHandle(p);
                if (h >= 0)
                {
                    handle = h;
                    before = selected.Clone();
                    UpdateState();
                    return;
                }
            }
            Shape hit = manager.Select(p);
            if (hit != null)
            {
                before = hit.Clone();
                dragStart = p;
                moving = true;
            }
            UpdateState();
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (manager == null)
            {
                return;
            }
            Point p = Clamp(e.Location);
            OnCursorMoved(p);
            Shape selected = manager.Selection.Selected;
            if (buildPressed && tool.HasValue)
            {
                preview = manager.BuildFromDrag(tool.Value, anchor, p);
                Invalidate();
            }
            else if (handle >= 0 && selected != null && before != null)
            {
                Shape candidate = before.Clone();
                candidate.MoveHandle(handle, p);
                ApplyLive(selected, candidate);
            }
            else if (moving && selected != null && before != null && e.Button == MouseButtons.Left)
            {
                Shape candidate = before.Clone();
                candidate.MoveBy(p.X - dragStart.X, p.Y - dragStart.Y);
                ApplyLive(selected, candidate);
            }
            else if (!tool.HasValue)
            {
                Cursor = manager.Selection.HitHandle(p) >= 0 ? Cursors.SizeNWSE :
                    (SelectionManager.HitTest(manager.Document, p) != null ? Cursors.SizeAll : Cursors.Default);
            }
        }

        /// <summary>Изменение отображается сразу, но только пока фигура остаётся в пределах рабочей области.</summary>
        private void ApplyLive(Shape selected, Shape candidate)
        {
            if (ShapeValidator.IsInside(candidate, manager.Document.CanvasSize))
            {
                selected.Assign(candidate);
                manager.Selection.Refresh();
                Invalidate();
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (manager == null || e.Button != MouseButtons.Left)
            {
                return;
            }
            Point p = Clamp(e.Location);
            if (buildPressed && tool.HasValue)
            {
                buildPressed = false;
                preview = null;
                bool click = Math.Abs(p.X - anchor.X) < 2 && Math.Abs(p.Y - anchor.Y) < 2;
                Shape shape = click ? manager.BuildDefault(tool.Value, anchor) : manager.BuildFromDrag(tool.Value, anchor, p);
                ValidationResult result = manager.CreateShape(shape);
                Invalidate();
                if (result.IsValid)
                {
                    OnStatus("Фигура «" + manager.Templates.Get(shape.Type).Name + "» создана");
                    tool = null;
                    Cursor = Cursors.Default;
                    UpdateState();
                    OnToolChanged();
                }
                else
                {
                    OnStatus(result.FirstMessage);
                }
                return;
            }
            Shape selected = manager.Selection.Selected;
            if ((handle >= 0 || moving) && selected != null && before != null)
            {
                Shape after = selected.Clone();
                ValidationResult result = manager.ApplyGeometry(selected, before, after);
                if (!result.IsValid)
                {
                    OnStatus(result.FirstMessage);
                }
                EventHandler edited = ShapeEdited;
                if (edited != null)
                {
                    edited(this, EventArgs.Empty);
                }
            }
            handle = -1;
            moving = false;
            before = null;
            UpdateState();
            Invalidate();
        }

        private void OnStatus(string text)
        {
            EventHandler<StatusEventArgs> handler = StatusMessage;
            if (handler != null)
            {
                handler(this, new StatusEventArgs(text, Point.Empty));
            }
        }

        private void OnCursorMoved(Point p)
        {
            EventHandler<StatusEventArgs> handler = CursorMoved;
            if (handler != null)
            {
                handler(this, new StatusEventArgs(null, p));
            }
        }

        private void OnToolChanged()
        {
            EventHandler handler = ToolChanged;
            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }
    }

    /// <summary>Сообщение для строки состояния и/или положение курсора.</summary>
    public class StatusEventArgs : EventArgs
    {
        public StatusEventArgs(string text, Point location)
        {
            Text = text;
            Location = location;
        }

        public string Text { get; private set; }

        public Point Location { get; private set; }
    }
}
