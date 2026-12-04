using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;
using Paint_App.Models;
using Paint_App.Services;

namespace Paint_App.Forms
{
    /// <summary>
    /// Поля ввода параметров фигуры (подпись + текстовое поле) с выводом ошибок
    /// компонентом ErrorProvider. Используется в диалоговом окне и панели свойств.
    /// </summary>
    internal sealed class ParameterFields
    {
        private readonly Dictionary<string, TextBox> boxes = new Dictionary<string, TextBox>();
        private readonly ErrorProvider errorProvider;
        private readonly List<string> names = new List<string>();

        public ParameterFields(TableLayoutPanel panel, ErrorProvider errorProvider)
        {
            Panel = panel;
            this.errorProvider = errorProvider;
        }

        public TableLayoutPanel Panel { get; private set; }

        /// <summary>Перестраивает поля для типа фигуры (параметры + толщина линии).</summary>
        public void Build(ShapeType? type)
        {
            Panel.SuspendLayout();
            Panel.Controls.Clear();
            Panel.RowStyles.Clear();
            boxes.Clear();
            names.Clear();
            if (type.HasValue)
            {
                names.AddRange(ShapeTemplate.GetParameterNames(type.Value));
                names.Add(ShapeValidator.StrokeWidthParameter);
            }
            Panel.ColumnCount = 2;
            Panel.RowCount = names.Count;
            for (int i = 0; i < names.Count; i++)
            {
                Panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
                var label = new Label
                {
                    Text = ShapeTemplate.GetCaption(names[i]) + ":",
                    AutoSize = true,
                    Anchor = AnchorStyles.Left
                };
                var box = new TextBox { Width = 70, Anchor = AnchorStyles.Left, Tag = names[i] };
                Panel.Controls.Add(label, 0, i);
                Panel.Controls.Add(box, 1, i);
                boxes[names[i]] = box;
            }
            Panel.ResumeLayout(true);
        }

        public bool IsEmpty
        {
            get { return names.Count == 0; }
        }

        public void SetValues(IDictionary<string, int> values, int strokeWidth)
        {
            foreach (KeyValuePair<string, int> pair in values)
            {
                TextBox box;
                if (boxes.TryGetValue(pair.Key, out box))
                {
                    box.Text = pair.Value.ToString(CultureInfo.InvariantCulture);
                }
            }
            TextBox widthBox;
            if (boxes.TryGetValue(ShapeValidator.StrokeWidthParameter, out widthBox))
            {
                widthBox.Text = strokeWidth.ToString(CultureInfo.InvariantCulture);
            }
            ClearErrors();
        }

        public Dictionary<string, string> GetTexts()
        {
            var result = new Dictionary<string, string>();
            foreach (string name in names)
            {
                result[name] = boxes[name].Text;
            }
            return result;
        }

        public void ClearErrors()
        {
            foreach (TextBox box in boxes.Values)
            {
                errorProvider.SetError(box, string.Empty);
            }
        }

        /// <summary>Показывает ошибки рядом с полями; ошибка положения – у первого поля.</summary>
        public void ShowErrors(ValidationResult result)
        {
            ClearErrors();
            foreach (ValidationError error in result.Errors)
            {
                TextBox box;
                if (!boxes.TryGetValue(error.Parameter, out box) && names.Count > 0)
                {
                    box = boxes[names[0]];
                }
                if (box != null && string.IsNullOrEmpty(errorProvider.GetError(box)))
                {
                    errorProvider.SetError(box, error.Message);
                }
            }
        }

        /// <summary>
        /// Разбирает и проверяет введённые значения: целые числа и толщина линии.
        /// Возвращает null, если есть ошибки (они добавлены в result).
        /// </summary>
        public Dictionary<string, int> ParseAndCheck(ValidationResult result, out int strokeWidth)
        {
            strokeWidth = 0;
            Dictionary<string, int> values = ShapeValidator.ParseIntegers(GetTexts(), result);
            if (!result.IsValid)
            {
                return null;
            }
            strokeWidth = values[ShapeValidator.StrokeWidthParameter];
            ShapeValidator.ValidateStrokeWidth(strokeWidth, result);
            values.Remove(ShapeValidator.StrokeWidthParameter);
            return result.IsValid ? values : null;
        }
    }
}
