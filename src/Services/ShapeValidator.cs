using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using Paint_App.Models;
using DrawingRectangle = System.Drawing.Rectangle;

namespace Paint_App.Services
{
    /// <summary>
    /// Проверка значений, введённых пользователем, и параметров фигуры.
    /// Порядок проверок: формат числа, толщина линии, допустимые диапазоны и
    /// вырожденность фигуры, положение в пределах рабочей области.
    /// </summary>
    public static class ShapeValidator
    {
        public const string StrokeWidthParameter = "StrokeWidth";
        public const string BoundsParameter = "Bounds";

        /// <summary>
        /// Проверяет, что каждое поле содержит целое число. Возвращает разобранные значения.
        /// </summary>
        public static Dictionary<string, int> ParseIntegers(IDictionary<string, string> fields, ValidationResult result)
        {
            var values = new Dictionary<string, int>();
            foreach (KeyValuePair<string, string> field in fields)
            {
                int value;
                string text = (field.Value ?? string.Empty).Trim();
                if (int.TryParse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out value))
                {
                    values[field.Key] = value;
                }
                else
                {
                    result.Add(field.Key, "Введите целое число");
                }
            }
            return values;
        }

        /// <summary>Проверяет толщину линии.</summary>
        public static void ValidateStrokeWidth(int strokeWidth, ValidationResult result)
        {
            if (strokeWidth < Shape.MinStrokeWidth || strokeWidth > Shape.MaxStrokeWidth)
            {
                result.Add(StrokeWidthParameter, "Толщина линии должна быть от 1 до 20 пикселей");
            }
        }

        /// <summary>Полная проверка параметров фигуры перед изменением документа.</summary>
        public static ValidationResult Validate(Shape shape, Size canvasSize)
        {
            var result = new ValidationResult();
            ValidateStrokeWidth(shape.StrokeWidth, result);
            if (!result.IsValid)
            {
                return result;
            }
            shape.Validate(result);
            if (!result.IsValid)
            {
                return result;
            }
            ValidateBounds(shape, canvasSize, result);
            return result;
        }

        /// <summary>
        /// Ограничивающий прямоугольник, расширенный на половину толщины линии,
        /// должен целиком лежать в пределах рабочей области.
        /// </summary>
        public static void ValidateBounds(Shape shape, Size canvasSize, ValidationResult result)
        {
            DrawingRectangle canvas = new DrawingRectangle(Point.Empty, canvasSize);
            DrawingRectangle bounds = shape.GetPaintBounds();
            if (!canvas.Contains(bounds))
            {
                result.Add(BoundsParameter, "Фигура выходит за границы рабочей области");
            }
        }

        /// <summary>Проверка только положения (используется при перетаскивании маркеров).</summary>
        public static bool IsInside(Shape shape, Size canvasSize)
        {
            var result = new ValidationResult();
            shape.Validate(result);
            if (result.IsValid)
            {
                ValidateBounds(shape, canvasSize, result);
            }
            return result.IsValid;
        }
    }
}
