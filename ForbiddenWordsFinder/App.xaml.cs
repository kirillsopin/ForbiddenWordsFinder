using ForbiddenWordsFinder.Services;
using System.Windows;

namespace ForbiddenWordsFinder
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            SingleInstance instance = new SingleInstance();

            if (instance.IsRunning())
            {
                MessageBox.Show("Програма вже запущена.");

                Shutdown();

                return;
            }

            base.OnStartup(e);
        }
    }
}
