using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace VSRPP_Part2.Lab10;

public partial class MainWindow : Window
{
    private Storyboard? _activeStoryboard;

    public MainWindow()
    {
        InitializeComponent();
        // MatrixAnimationUsingPath требует MatrixTransform в целевом элементе.
        Dot.RenderTransform = new MatrixTransform();
    }

    private void Start_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            // Останавливаем предыдущий запуск, чтобы повторный клик не создавал
            // несколько конкурирующих controllable-clock для одних свойств.
            _activeStoryboard?.Stop(this);
            _activeStoryboard = (Storyboard)Resources["Motion"];
            _activeStoryboard.Begin(this, HandoffBehavior.SnapshotAndReplace, isControllable: true);
        }
        catch (System.Exception ex)
        {
            _activeStoryboard = null;
            MessageBox.Show($"Не удалось запустить анимацию:\n{ex.Message}", "Ошибка анимации",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void Stop_Click(object sender, RoutedEventArgs e)
    {
        if (_activeStoryboard is null)
            return;

        try
        {
            _activeStoryboard.Stop(this);
            _activeStoryboard = null;
        }
        catch (System.Exception ex)
        {
            MessageBox.Show($"Не удалось остановить анимацию:\n{ex.Message}", "Ошибка анимации",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
