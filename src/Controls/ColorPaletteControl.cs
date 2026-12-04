using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Paint_App.Services;
using DrawingRectangle = System.Drawing.Rectangle;

namespace Paint_App.Controls
{
    /// <summary>Выбор цвета: Fill = true – цвет заливки, иначе цвет контура.</summary>
    public class ColorPickedEventArgs : EventArgs
    {
        public ColorPickedEventArgs(Color color, bool fill)
        {
            Color = color;
            Fill = fill;
        }

        public Color Color { get; private set; }

        public bool Fill { get; private set; }
    }

    /// <summary>
    /// Палитра цветов: сетка из 6 строк по 8 основных цветов и строки пользовательских цветов,
    /// индикаторы текущих цветов контура и заливки, кнопки «Без заливки» и «Другие цвета».
    /// Левая кнопка мыши задаёт цвет контура, правая – цвет заливки.
    /// </summary>
    public class ColorPaletteControl : Control
    {
        private const int Cell = 20;
        private const int Gap = 3;
        private const int Columns = 8;
        private const int BasicRows = 6;
        private const int CustomRows = 2;
        private const int IndicatorTop = 4;
        private const int IndicatorHeight = 40;
        private const int GridTop = IndicatorTop + IndicatorHeight + 8;

        private readonly Button noFillButton = new Button();
        private readonly Button moreColorsButton = new Button();
        private readonly ColorDialog colorDialog = new ColorDialog { FullOpen = true, AnyColor = true };
        private readonly ToolTip toolTip = new ToolTip();
        private DocumentManager manager;

        public ColorPaletteControl()
        {
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint, true);
            Width = Columns * (Cell + Gap) + Gap + 6;
            int customTop = CustomGridTop;
            int buttonsTop = customTop + CustomRows * (Cell + Gap) + 6;
            noFillButton.Text = "Без заливки";
            noFillButton.SetBounds(Gap, buttonsTop, Width - 2 * Gap, 26);
            noFillButton.Click += delegate { OnColorPicked(Color.Empty, true); };
            moreColorsButton.Text = "Другие цвета…";
            moreColorsButton.SetBounds(Gap, buttonsTop + 30, Width - 2 * Gap, 26);
            moreColorsButton.Click += OnMoreColors;
            Controls.Add(noFillButton);
            Controls.Add(moreColorsButton);
            Height = buttonsTop + 62;
            toolTip.SetToolTip(this, "Левая кнопка мыши – цвет контура, правая – цвет заливки");
        }

        public event EventHandler<ColorPickedEventArgs> ColorPicked;

        private static int CustomGridTop
        {
            get { return GridTop + BasicRows * (Cell + Gap) + 18; }
        }

        public DocumentManager Manager
        {
            get { return manager; }
            set
            {
                manager = value;
                manager.CurrentColorsChanged += delegate { Invalidate(); };
                Invalidate();
            }
        }

        private static DrawingRectangle CellBounds(int top, int index)
        {
            int row = index / Columns;
            int col = index % Columns;
            return new DrawingRectangle(Gap + col * (Cell + Gap), top + row * (Cell + Gap), Cell, Cell);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(SystemColors.Control);
            if (manager == null)
            {
                return;
            }
            // индикаторы текущих цветов
            using (var font = new Font(Font.FontFamily, 8f))
            {
                DrawIndicator(g, new DrawingRectangle(Gap, IndicatorTop, 28, 28), manager.StrokeColor);
                g.DrawString("Контур", font, Brushes.Black, Gap + 32, IndicatorTop + 7);
                DrawIndicator(g, new DrawingRectangle(Width / 2 + 4, IndicatorTop, 28, 28), manager.FillColor);
                g.DrawString("Заливка", font, Brushes.Black, Width / 2 + 36, IndicatorTop + 7);
                g.DrawString("Пользовательские цвета:", font, Brushes.Black, Gap, CustomGridTop - 16);
            }
            List<Color> basic = manager.Palette.BasicColors;
            for (int i = 0; i < basic.Count; i++)
            {
                DrawSwatch(g, CellBounds(GridTop, i), basic[i]);
            }
            List<Color> custom = manager.Palette.CustomColors;
            for (int i = 0; i < CustomRows * Columns; i++)
            {
                DrawingRectangle r = CellBounds(CustomGridTop, i);
                if (i < custom.Count)
                {
                    DrawSwatch(g, r, custom[i]);
                }
                else
                {
                    g.DrawRectangle(Pens.Silver, r);
                }
            }
        }

        private static void DrawSwatch(Graphics g, DrawingRectangle r, Color color)
        {
            using (var brush = new SolidBrush(color))
            {
                g.FillRectangle(brush, r);
            }
            g.DrawRectangle(Pens.Gray, r);
        }

        private static void DrawIndicator(Graphics g, DrawingRectangle r, Color color)
        {
            if (color.IsEmpty)
            {
                g.FillRectangle(Brushes.White, r);
                g.DrawLine(Pens.Red, r.Left, r.Bottom, r.Right, r.Top);
            }
            else
            {
                using (var brush = new SolidBrush(color))
                {
                    g.FillRectangle(brush, r);
                }
            }
            g.DrawRectangle(Pens.Black, r);
        }

        /// <summary>Номер образца вычисляется по координатам щелчка.</summary>
        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (manager == null || (e.Button != MouseButtons.Left && e.Button != MouseButtons.Right))
            {
                return;
            }
            bool fill = e.Button == MouseButtons.Right;
            Color? color = FindColor(e.Location);
            if (color.HasValue)
            {
                OnColorPicked(color.Value, fill);
            }
        }

        private Color? FindColor(Point p)
        {
            List<Color> basic = manager.Palette.BasicColors;
            for (int i = 0; i < basic.Count; i++)
            {
                if (CellBounds(GridTop, i).Contains(p))
                {
                    return basic[i];
                }
            }
            List<Color> custom = manager.Palette.CustomColors;
            for (int i = 0; i < custom.Count; i++)
            {
                if (CellBounds(CustomGridTop, i).Contains(p))
                {
                    return custom[i];
                }
            }
            return null;
        }

        /// <summary>«Другие цвета»: окно ColorDialog с развёрнутой областью настройки цвета.</summary>
        private void OnMoreColors(object sender, EventArgs e)
        {
            if (manager == null)
            {
                return;
            }
            List<Color> custom = manager.Palette.CustomColors;
            var oleColors = new int[custom.Count];
            for (int i = 0; i < custom.Count; i++)
            {
                oleColors[i] = ColorTranslator.ToOle(custom[i]);
            }
            colorDialog.CustomColors = oleColors;
            colorDialog.Color = manager.StrokeColor;
            if (colorDialog.ShowDialog(FindForm()) == DialogResult.OK)
            {
                manager.AddCustomColor(colorDialog.Color);
                Invalidate();
                OnColorPicked(colorDialog.Color, false);
            }
        }

        private void OnColorPicked(Color color, bool fill)
        {
            EventHandler<ColorPickedEventArgs> handler = ColorPicked;
            if (handler != null)
            {
                handler(this, new ColorPickedEventArgs(color, fill));
            }
            Invalidate();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                colorDialog.Dispose();
                toolTip.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
