using System;
using System.IO;
using System.Text;

namespace Paint_App.Infrastructure
{
    /// <summary>
    /// Журнал ошибок – текстовый файл UTF-8 в папке %LocalAppData%\PaintApp.
    /// Запись: дата и время, тип исключения, сообщение и стек вызовов.
    /// </summary>
    public static class Logger
    {
        private static readonly object Sync = new object();

        public static string LogPath
        {
            get
            {
                string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "PaintApp");
                return Path.Combine(folder, "errors.log");
            }
        }

        public static void Log(Exception exception)
        {
            if (exception == null)
            {
                return;
            }
            try
            {
                lock (Sync)
                {
                    string path = LogPath;
                    Directory.CreateDirectory(Path.GetDirectoryName(path));
                    var text = new StringBuilder()
                        .AppendFormat("{0:yyyy-MM-dd HH:mm:ss} {1}: {2}", DateTime.Now, exception.GetType().FullName, exception.Message)
                        .AppendLine()
                        .AppendLine(exception.StackTrace)
                        .AppendLine();
                    File.AppendAllText(path, text.ToString(), Encoding.UTF8);
                }
            }
            catch (IOException)
            {
                // журнал не должен приводить к новым ошибкам
            }
            catch (UnauthorizedAccessException)
            {
            }
        }
    }
}
