using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;

namespace Paint_App.Infrastructure
{
    /// <summary>Ошибка записи файла с понятным пользователю сообщением.</summary>
    public class FileSaveException : Exception
    {
        public FileSaveException(string message, Exception inner) : base(message, inner)
        {
        }
    }

    /// <summary>
    /// Сохранение изображения в файл PNG, JPEG или BMP. Изображение сначала записывается
    /// во временный файл в той же папке, затем временный файл заменяет целевой.
    /// </summary>
    public class FileService
    {
        public const string SaveFilter = "Изображение PNG (*.png)|*.png|Изображение JPEG (*.jpg)|*.jpg;*.jpeg|Точечный рисунок BMP (*.bmp)|*.bmp";

        /// <summary>Формат файла по расширению; по умолчанию PNG.</summary>
        public static ImageFormat GetFormat(string path)
        {
            string ext = (Path.GetExtension(path) ?? string.Empty).ToLowerInvariant();
            switch (ext)
            {
                case ".jpg":
                case ".jpeg":
                    return ImageFormat.Jpeg;
                case ".bmp":
                    return ImageFormat.Bmp;
                default:
                    return ImageFormat.Png;
            }
        }

        public void Save(Image image, string path)
        {
            string fullPath = Path.GetFullPath(path);
            string directory = Path.GetDirectoryName(fullPath);
            string tempPath = Path.Combine(directory ?? ".", "~" + Path.GetFileName(fullPath) + "." + Guid.NewGuid().ToString("N") + ".tmp");
            try
            {
                image.Save(tempPath, GetFormat(fullPath));
                if (File.Exists(fullPath))
                {
                    File.Replace(tempPath, fullPath, null);
                }
                else
                {
                    File.Move(tempPath, fullPath);
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                DeleteQuietly(tempPath);
                throw new FileSaveException("Нет прав на запись в выбранную папку", ex);
            }
            catch (DirectoryNotFoundException ex)
            {
                DeleteQuietly(tempPath);
                throw new FileSaveException("Папка для сохранения не найдена", ex);
            }
            catch (IOException ex)
            {
                DeleteQuietly(tempPath);
                throw new FileSaveException("Не удалось записать файл: " + ex.Message, ex);
            }
            catch (ExternalException ex)
            {
                // GDI+ сообщает об ошибках записи (в т.ч. нехватке прав) исключением ExternalException
                DeleteQuietly(tempPath);
                throw new FileSaveException("Не удалось записать файл. Проверьте права на запись и свободное место на диске", ex);
            }
        }

        private static void DeleteQuietly(string path)
        {
            try
            {
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }
            catch (IOException)
            {
            }
            catch (UnauthorizedAccessException)
            {
            }
        }
    }
}
