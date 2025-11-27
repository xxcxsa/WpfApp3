using System.Threading;
using System.Windows;

namespace Task2_DbAccessApp
{
    public partial class App : Application
    {
        static Mutex mutex;
        static bool ok;  

        protected override void OnStartup(StartupEventArgs e)
        {
            mutex = new Mutex(true, "DB_MUTEX", out ok);

            if (!ok)
            {
                MessageBox.Show("Приложение уже запущено!", "Ограничение");
                Shutdown();
                return;
            }

            base.OnStartup(e);
        }
    }
}