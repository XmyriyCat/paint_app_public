using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Paint_App.Controls;
using Paint_App.Infrastructure;
using Paint_App.Models;
using Paint_App.Services;

namespace Paint_App.Forms
{
    /// <summary>
    /// Главное окно: меню, панель инструментов, рабочая область, палитра, панель свойств
    /// и строка состояния. Обработчики событий только передают команды фасаду DocumentManager.
    /// </summary>
    public class MainForm : Form
    {
        private const string AppTitle = "Графический редактор";

        private readonly DocumentManager manager = new DocumentManager();
        private readonly CanvasControl canvas = new CanvasControl();
        private readonly ColorPaletteControl palette = new ColorPaletteControl();
        private readonly ErrorProvider propertiesErrors = new ErrorProvider();
        private readonly Dictionary<ShapeType, ToolStripButton> templateButtons = new Dictionary<ShapeType, ToolStripButton>();

        private ParameterFields propertyFields;
        private ShapeType? propertiesType;
        private ToolStripButton selectButton;
        private ToolStripButton undoButton;
        private ToolStripButton redoButton;
        private ToolStripComboBox widthBox;
        private ToolStripMenuItem undoItem;
        private ToolStripMenuItem redoItem;
        private ToolStripMenuItem deleteItem;
        private ToolStripStatusLabel coordsLabel;
        private ToolStripStatusLabel toolLabel;
        private ToolStripStatusLabel countLabel;
        private ToolStripStatusLabel messageLabel;
        private GroupBox propertiesBox;
        private Button applyButton;
        private Label propertiesHint;

        public MainForm()
        {
            InitializeComponent();
            canvas.Manager = manager;
            palette.Manager = manager;

            manager.Document.Changed += delegate { UpdateTitle(); UpdateCount(); RefreshProperties(); };
            manager.History.Changed += delegate { UpdateCommands(); };
            manager.Selection.SelectionChanged += delegate { UpdateCommands(); RefreshProperties(); };
            canvas.ToolChanged += delegate { UpdateToolButtons(); };
            canvas.StatusMessage += (s, e) => ShowMessage(e.Text);
            canvas.CursorMoved += (s, e) => coordsLabel.Text = string.Format("X: {0}  Y: {1}", e.Location.X, e.Location.Y);
            canvas.ShapeEdited += delegate { RefreshProperties(); };
            palette.ColorPicked += (s, e) => manager.ChangeColor(e.Color, e.Fill);

            UpdateTitle();
            UpdateCount();
            UpdateCommands();
            UpdateToolButtons();
            RefreshProperties();
        }

        private void InitializeComponent()
        {
            SuspendLayout();
            Text = AppTitle;
            Font = new Font("Segoe UI", 9f);
            ClientSize = new Size(1250, 700);
            MinimumSize = new Size(900, 600);
            StartPosition = FormStartPosition.CenterScreen;
            KeyPreview = true;

            // ---------------------------------------------------------------- главное меню
            var menu = new MenuStrip();
            var fileMenu = new ToolStripMenuItem("Файл");
            fileMenu.DropDownItems.Add(new ToolStripMenuItem("Сохранить как…", null, delegate { SaveAs(); }, Keys.Control | Keys.S));
            fileMenu.DropDownItems.Add(new ToolStripMenuItem("Очистить", null, delegate { ClearCanvas(); }));
            fileMenu.DropDownItems.Add(new ToolStripSeparator());
            fileMenu.DropDownItems.Add(new ToolStripMenuItem("Выход", null, delegate { Close(); }) { ShortcutKeyDisplayString = "Alt+F4" });
            var editMenu = new ToolStripMenuItem("Правка");
            undoItem = new ToolStripMenuItem("Отменить", null, delegate { Undo(); }, Keys.Control | Keys.Z);
            redoItem = new ToolStripMenuItem("Повторить", null, delegate { Redo(); }, Keys.Control | Keys.Y);
            deleteItem = new ToolStripMenuItem("Удалить", null, delegate { DeleteSelected(); }) { ShortcutKeyDisplayString = "Del" };
            editMenu.DropDownItems.Add(undoItem);
            editMenu.DropDownItems.Add(redoItem);
            editMenu.DropDownItems.Add(new ToolStripSeparator());
            editMenu.DropDownItems.Add(deleteItem);
            editMenu.DropDownItems.Add(new ToolStripMenuItem("Параметры фигуры…", null, delegate { ShowParametersDialog(); }, Keys.Control | Keys.P));
            var helpMenu = new ToolStripMenuItem("Справка");
            helpMenu.DropDownItems.Add(new ToolStripMenuItem("О программе", null, delegate { ShowAbout(); }));
            menu.Items.Add(fileMenu);
            menu.Items.Add(editMenu);
            menu.Items.Add(helpMenu);

            // ---------------------------------------------------------------- панель инструментов
            var tools = new ToolStrip { ImageScalingSize = new Size(24, 24), GripStyle = ToolStripGripStyle.Hidden };
            selectButton = new ToolStripButton("Выделение", CreateSelectIcon(), delegate { canvas.Tool = null; })
            {
                DisplayStyle = ToolStripItemDisplayStyle.ImageAndText,
                ToolTipText = "Режим выделения (Esc)"
            };
            tools.Items.Add(selectButton);
            tools.Items.Add(new ToolStripSeparator());
            // кнопки шаблонов формируются по списку шаблонов
            foreach (ShapeTemplate template in manager.Templates.Templates)
            {
                ShapeType type = template.Type;
                var button = new ToolStripButton(template.Name, template.Icon, delegate { canvas.Tool = type; })
                {
                    DisplayStyle = ToolStripItemDisplayStyle.ImageAndText,
                    ToolTipText = "Шаблон «" + template.Name + "»"
                };
                templateButtons[type] = button;
                tools.Items.Add(button);
            }
            tools.Items.Add(new ToolStripSeparator());
            tools.Items.Add(new ToolStripButton("Параметры…", null, delegate { ShowParametersDialog(); }) { ToolTipText = "Ввод точных параметров фигуры (Ctrl+P)" });
            tools.Items.Add(new ToolStripButton("Очистить", null, delegate { ClearCanvas(); }) { ToolTipText = "Удалить все фигуры" });
            undoButton = new ToolStripButton("Отменить", null, delegate { Undo(); }) { ToolTipText = "Отменить (Ctrl+Z)" };
            redoButton = new ToolStripButton("Повторить", null, delegate { Redo(); }) { ToolTipText = "Повторить (Ctrl+Y)" };
            tools.Items.Add(undoButton);
            tools.Items.Add(redoButton);
            tools.Items.Add(new ToolStripSeparator());
            tools.Items.Add(new ToolStripLabel("Толщина линии:"));
            widthBox = new ToolStripComboBox { DropDownStyle = ComboBoxStyle.DropDownList, AutoSize = false, Width = 50 };
            for (int i = Shape.MinStrokeWidth; i <= Shape.MaxStrokeWidth; i++)
            {
                widthBox.Items.Add(i);
            }
            widthBox.SelectedItem = manager.StrokeWidth;
            widthBox.SelectedIndexChanged += delegate { manager.StrokeWidth = (int)widthBox.SelectedItem; };
            tools.Items.Add(widthBox);

            // ---------------------------------------------------------------- строка состояния
            var status = new StatusStrip();
            coordsLabel = new ToolStripStatusLabel("X: 0  Y: 0") { AutoSize = false, Width = 120, TextAlign = ContentAlignment.MiddleLeft };
            toolLabel = new ToolStripStatusLabel { AutoSize = false, Width = 220, TextAlign = ContentAlignment.MiddleLeft };
            countLabel = new ToolStripStatusLabel { AutoSize = false, Width = 90, TextAlign = ContentAlignment.MiddleLeft };
            messageLabel = new ToolStripStatusLabel { Spring = true, TextAlign = ContentAlignment.MiddleLeft };
            status.Items.AddRange(new ToolStripItem[] { coordsLabel, toolLabel, countLabel, messageLabel });

            // ---------------------------------------------------------------- правая панель: палитра и свойства
            var right = new Panel { Dock = DockStyle.Right, Width = palette.Width + 24, Padding = new Padding(8) };
            palette.Dock = DockStyle.Top;
            propertiesBox = new GroupBox { Text = "Свойства фигуры", Dock = DockStyle.Fill, Padding = new Padding(6) };
            var propertiesTable = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true };
            propertyFields = new ParameterFields(propertiesTable, propertiesErrors);
            propertiesErrors.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            applyButton = new Button { Text = "Применить", Dock = DockStyle.Top, Height = 28 };
            applyButton.Click += delegate { ApplyProperties(); };
            propertiesHint = new Label { Dock = DockStyle.Top, Height = 40, ForeColor = SystemColors.GrayText, Text = "Выделите фигуру, чтобы изменить её параметры" };
            propertiesBox.Controls.Add(applyButton);
            propertiesBox.Controls.Add(propertiesTable);
            propertiesBox.Controls.Add(propertiesHint);
            right.Controls.Add(propertiesBox);
            right.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 8 });
            right.Controls.Add(palette);

            // ---------------------------------------------------------------- рабочая область
            var canvasHost = new Panel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = Color.FromArgb(220, 222, 226) };
            canvas.Location = new Point(10, 10);
            canvasHost.Controls.Add(canvas);

            Controls.Add(canvasHost);
            Controls.Add(right);
            Controls.Add(tools);
            Controls.Add(status);
            Controls.Add(menu);
            MainMenuStrip = menu;
            ResumeLayout(true);
        }

        private static Image CreateSelectIcon()
        {
            var bitmap = new Bitmap(24, 24);
            using (Graphics g = Graphics.FromImage(bitmap))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                Point[] arrow = { new Point(6, 3), new Point(6, 20), new Point(10, 16), new Point(13, 22), new Point(15, 21), new Point(12, 15), new Point(18, 15) };
                g.FillPolygon(Brushes.White, arrow);
                g.DrawPolygon(Pens.Black, arrow);
            }
            return bitmap;
        }

        // ---------------------------------------------------------------- команды

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            bool inTextBox = ActiveControl is TextBoxBase || (ActiveControl is ContainerControl && ((ContainerControl)ActiveControl).ActiveControl is TextBoxBase);
            if (!inTextBox && keyData == Keys.Delete)
            {
                DeleteSelected();
                return true;
            }
            if (keyData == Keys.Escape && !inTextBox)
            {
                canvas.CancelOperation();
                canvas.Tool = null;
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void ShowParametersDialog()
        {
            ShapeType type = canvas.Tool ?? ShapeType.Rectangle;
            canvas.CancelOperation();
            using (var dialog = new ShapeParametersDialog(manager, type))
            {
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    ValidationResult result = manager.CreateShape(dialog.Result);
                    if (result.IsValid)
                    {
                        canvas.Tool = null;
                        ShowMessage("Фигура «" + manager.Templates.Get(type).Name + "» создана по введённым параметрам");
                    }
                    else
                    {
                        ShowMessage(result.FirstMessage);
                    }
                }
            }
        }

        private void DeleteSelected()
        {
            if (manager.RemoveSelected())
            {
                ShowMessage("Фигура удалена");
            }
        }

        private void ClearCanvas()
        {
            if (manager.Document.Shapes.Count == 0)
            {
                ShowMessage("Рабочая область уже пуста");
                return;
            }
            if (MessageBox.Show(this, "Удалить все фигуры с рабочей области?", AppTitle,
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                manager.Clear();
                ShowMessage("Рабочая область очищена");
            }
        }

        private void Undo()
        {
            Commands.ICommand command = manager.Undo();
            if (command != null)
            {
                ShowMessage("Отменено: " + command.Name);
            }
        }

        private void Redo()
        {
            Commands.ICommand command = manager.Redo();
            if (command != null)
            {
                ShowMessage("Повторено: " + command.Name);
            }
        }

        private bool SaveAs()
        {
            using (var dialog = new SaveFileDialog())
            {
                dialog.Filter = FileService.SaveFilter;
                dialog.DefaultExt = "png";
                dialog.AddExtension = true;
                dialog.FileName = string.IsNullOrEmpty(manager.Document.FilePath) ? "Рисунок.png" : Path.GetFileName(manager.Document.FilePath);
                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    return false;
                }
                try
                {
                    manager.Save(dialog.FileName);
                    UpdateTitle();
                    ShowMessage("Изображение сохранено: " + dialog.FileName);
                    return true;
                }
                catch (FileSaveException ex)
                {
                    Logger.Log(ex);
                    MessageBox.Show(this, ex.Message, AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    ShowMessage(ex.Message);
                    return false;
                }
            }
        }

        private void ShowAbout()
        {
            MessageBox.Show(this,
                "Графический редактор (PaintApp)\n\nПостроение изображений из линий, кругов, квадратов и прямоугольников.\n" +
                "Курсовой проект по дисциплине «Конструирование программного обеспечения».",
                "О программе", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (e.Cancel || !manager.Document.IsModified)
            {
                return;
            }
            DialogResult answer = MessageBox.Show(this, "Сохранить изменения в изображении?", AppTitle,
                MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            if (answer == DialogResult.Cancel || (answer == DialogResult.Yes && !SaveAs()))
            {
                e.Cancel = true;
            }
        }

        // ---------------------------------------------------------------- панель свойств

        private void RefreshProperties()
        {
            Shape shape = manager.Selection.Selected;
            ShapeType? type = shape == null ? (ShapeType?)null : shape.Type;
            if (type != propertiesType)
            {
                propertyFields.Build(type);
                propertiesType = type;
            }
            propertiesHint.Visible = shape == null;
            applyButton.Visible = shape != null;
            propertiesBox.Text = shape == null ? "Свойства фигуры" : "Свойства: " + manager.Templates.Get(shape.Type).Name;
            if (shape != null)
            {
                propertyFields.SetValues(shape.GetParameters(), shape.StrokeWidth);
            }
        }

        private void ApplyProperties()
        {
            Shape shape = manager.Selection.Selected;
            if (shape == null)
            {
                return;
            }
            var result = new ValidationResult();
            int strokeWidth;
            Dictionary<string, int> values = propertyFields.ParseAndCheck(result, out strokeWidth);
            if (values != null)
            {
                Shape after = shape.Clone();
                after.SetParameters(values);
                after.StrokeWidth = strokeWidth;
                result = manager.ApplyGeometry(shape, shape.Clone(), after);
                if (result.IsValid)
                {
                    ShowMessage("Параметры фигуры изменены");
                    RefreshProperties();
                    return;
                }
            }
            propertyFields.ShowErrors(result);
            ShowMessage(result.FirstMessage);
        }

        // ---------------------------------------------------------------- обновление интерфейса

        private void ShowMessage(string text)
        {
            messageLabel.Text = text ?? string.Empty;
        }

        private void UpdateTitle()
        {
            string name = string.IsNullOrEmpty(manager.Document.FilePath) ? "Без имени" : Path.GetFileName(manager.Document.FilePath);
            Text = name + (manager.Document.IsModified ? "*" : string.Empty) + " – " + AppTitle;
        }

        private void UpdateCount()
        {
            countLabel.Text = "Фигур: " + manager.Document.Shapes.Count;
        }

        private void UpdateCommands()
        {
            undoButton.Enabled = undoItem.Enabled = manager.History.CanUndo;
            redoButton.Enabled = redoItem.Enabled = manager.History.CanRedo;
            deleteItem.Enabled = manager.Selection.Selected != null;
        }

        private void UpdateToolButtons()
        {
            selectButton.Checked = !canvas.Tool.HasValue;
            foreach (KeyValuePair<ShapeType, ToolStripButton> pair in templateButtons)
            {
                pair.Value.Checked = canvas.Tool == pair.Key;
            }
            toolLabel.Text = "Инструмент: " + (canvas.Tool.HasValue ? manager.Templates.Get(canvas.Tool.Value).Name : "Выделение");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                propertiesErrors.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
