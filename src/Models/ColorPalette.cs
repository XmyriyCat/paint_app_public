using System.Collections.Generic;
using System.Drawing;

namespace Paint_App.Models
{
    /// <summary>
    /// Расширенная палитра: 48 основных цветов и до 16 пользовательских.
    /// </summary>
    public class ColorPalette
    {
        public const int MaxCustomColors = 16;

        private static readonly int[] BasicArgb =
        {
            0xFF8080, 0xFFFF80, 0x80FF80, 0x00FF80, 0x80FFFF, 0x0080FF, 0xFF80C0, 0xFF80FF,
            0xFF0000, 0xFFFF00, 0x80FF00, 0x00FF40, 0x00FFFF, 0x0080C0, 0x8080C0, 0xFF00FF,
            0x804040, 0xFF8040, 0x00FF00, 0x008080, 0x004080, 0x8080FF, 0x800040, 0xFF0080,
            0x800000, 0xFF8000, 0x008000, 0x008040, 0x0000FF, 0x0000A0, 0x800080, 0x8000FF,
            0x400000, 0x804000, 0x004000, 0x004040, 0x000080, 0x000040, 0x400040, 0x400080,
            0x000000, 0x808000, 0x808040, 0x808080, 0x408080, 0xC0C0C0, 0x400040, 0xFFFFFF
        };

        public ColorPalette()
        {
            BasicColors = new List<Color>(BasicArgb.Length);
            foreach (int rgb in BasicArgb)
            {
                BasicColors.Add(Color.FromArgb(255, (rgb >> 16) & 0xFF, (rgb >> 8) & 0xFF, rgb & 0xFF));
            }
            CustomColors = new List<Color>(MaxCustomColors);
        }

        /// <summary>48 основных цветов (6 строк по 8).</summary>
        public List<Color> BasicColors { get; private set; }

        /// <summary>Пользовательские цвета, не более 16.</summary>
        public List<Color> CustomColors { get; private set; }

        /// <summary>
        /// Добавляет пользовательский цвет; при переполнении вытесняется самый старый.
        /// Возвращает false, если цвет уже есть в палитре.
        /// </summary>
        public bool AddCustomColor(Color color)
        {
            Color opaque = Color.FromArgb(255, color.R, color.G, color.B);
            foreach (Color c in BasicColors)
            {
                if (c.ToArgb() == opaque.ToArgb())
                {
                    return false;
                }
            }
            foreach (Color c in CustomColors)
            {
                if (c.ToArgb() == opaque.ToArgb())
                {
                    return false;
                }
            }
            if (CustomColors.Count == MaxCustomColors)
            {
                CustomColors.RemoveAt(0);
            }
            CustomColors.Add(opaque);
            return true;
        }
    }
}
