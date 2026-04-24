using System;
using System.Windows.Forms;

namespace ConcertHallApp;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Pre-flight DB check (shows friendly error if DB is down)
        try
        {
            using var conn = Db.CreateConnection();
            conn.Open();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Не удалось подключиться к базе данных.\n\n" +
                "Проверьте, что Docker запущен и выполнен start.bat.\n\n" +
                $"Текст ошибки: {ex.Message}",
                "Ошибка подключения к БД",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
            return;
        }

        Application.Run(new LoginForm());
    }
}
