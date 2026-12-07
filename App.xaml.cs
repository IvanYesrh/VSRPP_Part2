using System.Configuration;
using System.Data;
using System.Windows;

namespace VSRPP_Part2
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // ==========================================
            // ВЫБОР ЛАБЫ
            // ==========================================

            
            var Window = new Lab5.MainWindow();
            Window.Show();

            
        }
    }

}
