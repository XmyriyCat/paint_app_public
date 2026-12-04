using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Paint_App.Models;
using Paint_App.Services;

namespace Paint_App.Forms
{
    /// <summary>
    /// Диалоговое окно ввода точных параметров новой фигуры. Набор полей зависит от шаблона;
    /// некорректные значения подсвечиваются, окно не закрывается до их исправления или отмены.
    /// </summary>
    public class ShapeParametersDialog : Form
    {
        private readonly DocumentManager manager;
        private readonly ShapeType type;
        private readonly ParameterFields fields;
        private readonly ErrorProvider errorProvider = new ErrorProvider();
        private readonly Label messageLabel = new Label();

        public ShapeParametersDialog(DocumentManager manager, ShapeType type)
        {
            this.manager = manager;
            this.type = type;
            errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;

            Text = "Параметры фигуры – " + manager.Templates.Get(type).Name;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Font = new Font("Segoe UI", 9f);
            ClientSize = new Size(330, 250);

            var table = new TableLayoutPanel { Location = new Point(12, 12), Size = new Size(300, 150), AutoSize = true };
            Controls.Add(table);
            fields = new ParameterFields(table, errorProvider);
            fields.Build(type);

            // значения по умолчанию – шаблон в центре рабочей области
            Size canvas = manager.Document.CanvasSize;
            Shape sample = manager.BuildDefault(type, DefaultAnchor(type, canvas));
            fields.SetValues(sample.GetParameters(), manager.StrokeWidth);

            messageLabel.ForeColor = Color.Firebrick;
            messageLabel.AutoSize = false;
            messageLabel.SetBounds(12, 0, 306, 34);
            Controls.Add(messageLabel);

            var ok = new Button { Text = "ОК", DialogResult = DialogResult.None, Size = new Size(90, 28) };
            var cancel = new Button { Text = "Отмена", DialogResult = DialogResult.Cancel, Size = new Size(90, 28) };
            ok.Click += OnOk;
            Controls.Add(ok);
            Controls.Add(cancel);
            AcceptButton = ok;
            CancelButton = cancel;

            table.PerformLayout();
            int top = table.Bottom + 6;
            messageLabel.Top = top;
            ok.Location = new Point(ClientSize.Width - 2 * 96 - 6, top + 40);
            cancel.Location = new Point(ClientSize.Width - 96 - 6, top + 40);
            ClientSize = new Size(ClientSize.Width, ok.Bottom + 12);
        }

        /// <summary>Созданная фигура (после нажатия «ОК»).</summary>
        public Shape Result { get; private set; }

        private static Point DefaultAnchor(ShapeType type, Size canvas)
        {
            switch (type)
            {
                case ShapeType.Line: return new Point(canvas.Width / 2 - 50, canvas.Height / 2);
                case ShapeType.Rectangle: return new Point(canvas.Width / 2 - 80, canvas.Height / 2 - 50);
                default: return new Point(canvas.Width / 2, canvas.Height / 2);
            }
        }

        private void OnOk(object sender, EventArgs e)
        {
            var result = new ValidationResult();
            int strokeWidth;
            Dictionary<string, int> values = fields.ParseAndCheck(result, out strokeWidth);
            if (values != null)
            {
                Shape shape = manager.BuildFromParameters(type, values, strokeWidth);
                result = ShapeValidator.Validate(shape, manager.Document.CanvasSize);
                if (result.IsValid)
                {
                    Result = shape;
                    DialogResult = DialogResult.OK;
                    Close();
                    return;
                }
            }
            fields.ShowErrors(result);
            messageLabel.Text = result.FirstMessage;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                errorProvider.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
