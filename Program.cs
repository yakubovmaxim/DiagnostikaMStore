using DiagnostikaMStore.Data;
using DiagnostikaMStore.Forms;

namespace DiagnostikaMStore;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        try
        {
            DatabaseInitializer.Initialize();
        }
        catch (Exception exception)
        {
            MessageBox.Show(
                "Не удалось подготовить базу данных.\n\n" +
                "Проверьте, что SQL Server Express запущен, а строка подключения указана верно.\n\n" +
                exception.Message,
                "Ошибка подключения к базе данных",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            return;
        }

        Application.Run(new LoginForm());
    }    
}
