using System.Windows;
using System.Windows.Controls;

namespace Lab4
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        // Переключение панелей при выборе категории
        private void Category_Checked(object sender, RoutedEventArgs e)
        {
            // Проверка на null нужна, так как событие Checked срабатывает 
            // до того, как все элементы будут проинициализированы
            if (panelEmployees == null) return;

            // Скрываем все панели
            panelEmployees.Visibility = Visibility.Collapsed;
            panelProjects.Visibility = Visibility.Collapsed;
            panelContacts.Visibility = Visibility.Collapsed;

            // Показываем нужную
            if (rbEmployees.IsChecked == true)
            {
                panelEmployees.Visibility = Visibility.Visible;
            }
            else if (rbProjects.IsChecked == true)
            {
                panelProjects.Visibility = Visibility.Visible;
            }
            else if (rbContacts.IsChecked == true)
            {
                panelContacts.Visibility = Visibility.Visible;
            }
        }

        // Обработчик кнопки "О программе"
        private void btnAbout_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Многооконный справочник.\nЛабораторная №4, Вариант 4.\nДемонстрация GridSplitter и панелей компоновки.",
                            "О программе", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        // Обработчик кнопки "Выход"
        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}