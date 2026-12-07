using System.Windows;
using System.Windows.Media;

namespace Lab5
{
    public partial class MainWindow : Window
    {
        private bool _isLightTheme = true;

        public MainWindow()
        {
            InitializeComponent();
        }

        // Демонстрация DynamicResource: меняем ресурс в коде
        private void btnChangeBg_Click(object sender, RoutedEventArgs e)
        {
            if (_isLightTheme)
            {
                // Меняем цвет на темный
                this.Resources["DynamicBgColor"] = new SolidColorBrush(Color.FromRgb(44, 62, 80));
                _isLightTheme = false;
            }
            else
            {
                // Возвращаем светлый
                this.Resources["DynamicBgColor"] = new SolidColorBrush(Color.FromRgb(253, 254, 254));
                _isLightTheme = true;
            }
        }
    }
}