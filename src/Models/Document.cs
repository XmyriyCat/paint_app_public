using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Drawing;
using DrawingRectangle = System.Drawing.Rectangle;

namespace Paint_App.Models
{
    /// <summary>
    /// Аргументы события изменения документа: изменившийся участок рабочей области.
    /// </summary>
    public class DocumentChangedEventArgs : EventArgs
    {
        public DocumentChangedEventArgs(DrawingRectangle area)
        {
            Area = area;
        }

        /// <summary>Участок для перерисовки; пустой прямоугольник – вся рабочая область.</summary>
        public DrawingRectangle Area { get; private set; }
    }

    /// <summary>
    /// Документ – упорядоченный список фигур. Порядок задаёт порядок отрисовки:
    /// фигура, добавленная позже, рисуется поверх ранее добавленных.
    /// </summary>
    public class Document
    {
        public static readonly Size DefaultCanvasSize = new Size(1000, 600);

        private readonly List<Shape> shapes = new List<Shape>();

        public Document()
        {
            CanvasSize = DefaultCanvasSize;
            Shapes = shapes.AsReadOnly();
        }

        /// <summary>Размер рабочей области, пикселей.</summary>
        public Size CanvasSize { get; private set; }

        /// <summary>Фигуры в порядке отрисовки (только для чтения).</summary>
        public ReadOnlyCollection<Shape> Shapes { get; private set; }

        /// <summary>Путь к последнему сохранённому файлу.</summary>
        public string FilePath { get; set; }

        /// <summary>Признак несохранённых изменений.</summary>
        public bool IsModified { get; set; }

        /// <summary>Вызывается при любом изменении документа.</summary>
        public event EventHandler<DocumentChangedEventArgs> Changed;

        public int IndexOf(Shape shape)
        {
            return shapes.IndexOf(shape);
        }

        /// <summary>Добавляет фигуру в конец списка (на передний план).</summary>
        public void Add(Shape shape)
        {
            Insert(shapes.Count, shape);
        }

        public void Insert(int index, Shape shape)
        {
            if (shape == null)
            {
                throw new ArgumentNullException(nameof(shape));
            }
            shapes.Insert(index, shape);
            OnChanged(shape.GetPaintBounds());
        }

        public void Remove(Shape shape)
        {
            int index = shapes.IndexOf(shape);
            if (index >= 0)
            {
                shapes.RemoveAt(index);
                OnChanged(shape.GetPaintBounds());
            }
        }

        /// <summary>Удаляет все фигуры.</summary>
        public void Clear()
        {
            shapes.Clear();
            OnChanged(DrawingRectangle.Empty);
        }

        public void AddRange(IEnumerable<Shape> items)
        {
            shapes.AddRange(items);
            OnChanged(DrawingRectangle.Empty);
        }

        /// <summary>Сообщает об изменении параметров фигуры (размер, положение, цвет).</summary>
        public void NotifyShapeChanged(DrawingRectangle area)
        {
            OnChanged(area);
        }

        private void OnChanged(DrawingRectangle area)
        {
            IsModified = true;
            EventHandler<DocumentChangedEventArgs> handler = Changed;
            if (handler != null)
            {
                handler(this, new DocumentChangedEventArgs(area));
            }
        }
    }
}
