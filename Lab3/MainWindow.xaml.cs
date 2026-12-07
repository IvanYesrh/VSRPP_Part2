using System.Windows;

namespace Lab3
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnGreet_Click(object sender, RoutedEventArgs e)
        {
            // Получаем имя и убираем лишние пробелы по краям
            string name = txtName.Text.Trim();

            // Проверка на пустое поле
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Пожалуйста, введите имя!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Формируем приветствие в зависимости от выбранного пола (Вариант 4)
            string greeting;

            if (rbFemale.IsChecked == true)
            {
                greeting = $"Здравствуйте, госпожа {name}!";
            }
            else
            {
                // По умолчанию (если выбран мужской или ничего не выбрано)
                greeting = $"Здравствуйте, господин {name}!";
            }

            // Выводим результат на экран двумя способами (как требует задание)
            txtResult.Text = greeting; // 1. В TextBlock
            MessageBox.Show(greeting, "Приветствие", MessageBoxButton.OK, MessageBoxImage.Information); // 2. В MessageBox
        }
    }
}