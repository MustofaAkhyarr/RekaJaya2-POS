using OptikRekajaya.Database;
using OptikRekajaya.Views;
using System.Windows;

namespace OptikRekajaya
{
    public partial class App : Application
    {
        public App()
        {
            this.DispatcherUnhandledException += (s, e) =>
            {
                System.IO.File.WriteAllText("crash.log", e.Exception.ToString());
            };
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            
            // Inisialisasi Database
            DatabaseHelper.InitializeDatabase();

            // Tampilkan Window Login
            var loginWin = new LoginWindow();
            loginWin.Show();
        }
    }
}
