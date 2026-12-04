using System;
using System.Threading;
using System.Windows.Forms;
using Paint_App.Forms;
using Paint_App.Infrastructure;

namespace Paint_App
{
    internal static class Program
    {
        /// <summary>
        /// Главная точка входа для приложения.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // непредвиденные исключения записываются в журнал, пользователь получает сообщение,
            // после чего работа программы продолжается
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += OnThreadException;
            AppDomain.CurrentDomain.UnhandledException += OnUnhandledException;

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }

        private static void OnThreadException(object sender, ThreadExceptionEventArgs e)
        {
            Logger.Log(e.Exception);
            MessageBox.Show("Произошла непредвиденная ошибка: " + e.Exception.Message +
                            "\nСведения об ошибке записаны в журнал.", "Графический редактор",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private static void OnUnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            Logger.Log(e.ExceptionObject as Exception);
        }
    }
}
