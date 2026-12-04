using System;
using System.Collections.Generic;
using System.Drawing;
using Paint_App.Commands;
using Paint_App.Infrastructure;
using Paint_App.Models;

namespace Paint_App.Services
{
    /// <summary>
    /// Фасад операций над документом. Форма и элементы управления вызывают только его методы:
    /// создать фигуру, удалить выбранную, изменить цвет или размеры, очистить, отменить, сохранить.
    /// </summary>
    public class DocumentManager
    {
        private readonly ImageRenderer renderer = new ImageRenderer();
        private readonly FileService fileService = new FileService();
        private int strokeWidth = ShapeTemplate.DefaultStrokeWidthValue;

        public DocumentManager()
        {
            Document = new Document();
            Templates = new ShapeManager();
            Selection = new SelectionManager();
            History = new HistoryManager();
            Palette = new ColorPalette();
            StrokeColor = Color.Black;
            FillColor = Color.Empty;
            Document.IsModified = false;
        }

        public Document Document { get; private set; }

        public ShapeManager Templates { get; private set; }

        public SelectionManager Selection { get; private set; }

        public HistoryManager History { get; private set; }

        public ColorPalette Palette { get; private set; }

        /// <summary>Текущий цвет контура для новых фигур.</summary>
        public Color StrokeColor { get; private set; }

        /// <summary>Текущий цвет заливки для новых фигур (Color.Empty – без заливки).</summary>
        public Color FillColor { get; private set; }

        /// <summary>Текущая толщина линии для новых фигур.</summary>
        public int StrokeWidth
        {
            get { return strokeWidth; }
            set
            {
                var result = new ValidationResult();
                ShapeValidator.ValidateStrokeWidth(value, result);
                if (!result.IsValid)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), result.FirstMessage);
                }
                strokeWidth = value;
            }
        }

        /// <summary>Вызывается при изменении текущих цветов.</summary>
        public event EventHandler CurrentColorsChanged;

        // ---------------------------------------------------------------- создание фигур

        /// <summary>Фигура с параметрами шаблона по умолчанию (щелчок мыши).</summary>
        public Shape BuildDefault(ShapeType type, Point anchor)
        {
            return Templates.Get(type).CreateDefault(anchor, StrokeColor, FillColor, StrokeWidth);
        }

        /// <summary>Фигура по опорной точке и положению курсора (протягивание мыши).</summary>
        public Shape BuildFromDrag(ShapeType type, Point p0, Point p)
        {
            return Templates.Get(type).CreateFromDrag(p0, p, StrokeColor, FillColor, StrokeWidth);
        }

        /// <summary>Фигура по значениям, введённым в диалоговом окне.</summary>
        public Shape BuildFromParameters(ShapeType type, IDictionary<string, int> parameters, int width)
        {
            return Templates.Get(type).CreateFromParameters(parameters, StrokeColor, FillColor, width);
        }

        /// <summary>
        /// Проверяет фигуру и при отсутствии ошибок выполняет команду AddShapeCommand
        /// через менеджер истории; новая фигура выделяется.
        /// </summary>
        public ValidationResult CreateShape(Shape shape)
        {
            ValidationResult result = ShapeValidator.Validate(shape, Document.CanvasSize);
            if (result.IsValid)
            {
                History.Execute(new AddShapeCommand(Document, shape));
                Selection.Select(shape);
            }
            return result;
        }

        // ---------------------------------------------------------------- редактирование

        public Shape Select(Point point)
        {
            Shape shape = SelectionManager.HitTest(Document, point);
            Selection.Select(shape);
            return shape;
        }

        public void ClearSelection()
        {
            Selection.Clear();
        }

        /// <summary>Удаляет выбранную фигуру (RemoveShapeCommand).</summary>
        public bool RemoveSelected()
        {
            Shape shape = Selection.Selected;
            if (shape == null)
            {
                return false;
            }
            Selection.Clear();
            History.Execute(new RemoveShapeCommand(Document, shape));
            return true;
        }

        /// <summary>
        /// Устанавливает текущий цвет контура или заливки; если фигура выделена,
        /// меняет её цвет командой ChangeColorCommand.
        /// </summary>
        public void ChangeColor(Color color, bool fill)
        {
            if (fill)
            {
                FillColor = color;
            }
            else
            {
                StrokeColor = color.IsEmpty ? Color.Black : color;
            }
            Shape shape = Selection.Selected;
            if (shape != null)
            {
                if (fill && shape.Type == ShapeType.Line)
                {
                    // у линии нет заливки
                }
                else
                {
                    Color current = fill ? shape.FillColor : shape.StrokeColor;
                    Color target = fill ? FillColor : StrokeColor;
                    if (current.ToArgb() != target.ToArgb() || current.IsEmpty != target.IsEmpty)
                    {
                        History.Execute(new ChangeColorCommand(Document, shape, fill, target));
                    }
                }
            }
            EventHandler handler = CurrentColorsChanged;
            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }

        /// <summary>
        /// Применяет новые размеры, положение или толщину линии к фигуре (ResizeShapeCommand).
        /// before – состояние до изменения, after – новое состояние.
        /// </summary>
        public ValidationResult ApplyGeometry(Shape shape, Shape before, Shape after)
        {
            ValidationResult result = ShapeValidator.Validate(after, Document.CanvasSize);
            if (!result.IsValid)
            {
                shape.Assign(before);
                Document.NotifyShapeChanged(System.Drawing.Rectangle.Empty);
                return result;
            }
            if (!SameGeometry(before, after))
            {
                shape.Assign(before);
                History.Execute(new ResizeShapeCommand(Document, shape, before, after));
            }
            Selection.Refresh();
            return result;
        }

        private static bool SameGeometry(Shape a, Shape b)
        {
            if (a.StrokeWidth != b.StrokeWidth)
            {
                return false;
            }
            Dictionary<string, int> pa = a.GetParameters();
            Dictionary<string, int> pb = b.GetParameters();
            foreach (KeyValuePair<string, int> pair in pa)
            {
                int value;
                if (!pb.TryGetValue(pair.Key, out value) || value != pair.Value)
                {
                    return false;
                }
            }
            return true;
        }

        /// <summary>Полная очистка рабочей области (ClearCommand).</summary>
        public bool Clear()
        {
            if (Document.Shapes.Count == 0)
            {
                return false;
            }
            Selection.Clear();
            History.Execute(new ClearCommand(Document));
            return true;
        }

        public ICommand Undo()
        {
            ICommand command = History.Undo();
            DropMissingSelection();
            return command;
        }

        public ICommand Redo()
        {
            ICommand command = History.Redo();
            DropMissingSelection();
            return command;
        }

        /// <summary>Если отменённая операция удалила выделенную фигуру, выделение снимается.</summary>
        private void DropMissingSelection()
        {
            if (Selection.Selected != null && Document.IndexOf(Selection.Selected) < 0)
            {
                Selection.Clear();
            }
            else
            {
                Selection.Refresh();
            }
        }

        // ---------------------------------------------------------------- цвета и файлы

        public bool AddCustomColor(Color color)
        {
            return Palette.AddCustomColor(color);
        }

        /// <summary>
        /// Сохраняет изображение в файл. При ошибке записи выбрасывает FileSaveException,
        /// документ и признак несохранённых изменений не меняются.
        /// </summary>
        public void Save(string path)
        {
            using (Bitmap bitmap = renderer.Render(Document))
            {
                fileService.Save(bitmap, path);
            }
            Document.FilePath = path;
            Document.IsModified = false;
        }
    }
}
