using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace VSRPP_Part2.Lab10;

public partial class MainWindow : Window
{
    private Storyboard? _activeStoryboard;
    private bool _isPaused;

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
            _activeStoryboard?.Stop(this);
            _isPaused = false;
            PauseButton.Content = "Пауза";
            _activeStoryboard = (Storyboard)Resources["Motion"];
            _activeStoryboard.Begin(this, HandoffBehavior.SnapshotAndReplace, isControllable: true);
        }
        catch (System.Exception ex)
        {
            _activeStoryboard = null;
            _isPaused = false;
            PauseButton.Content = "Пауза";
            MessageBox.Show($"Не удалось запустить анимацию:\n{ex.Message}", "Ошибка анимации",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void Pause_Click(object sender, RoutedEventArgs e)
    {
        if (_activeStoryboard is null)
            return;

        try
        {
            if (_isPaused)
            {
                _activeStoryboard.Resume(this);
                _isPaused = false;
                PauseButton.Content = "Пауза";
            }
            else
            {
                _activeStoryboard.Pause(this);
                _isPaused = true;
                PauseButton.Content = "Продолжить";
            }
        }
        catch (System.Exception ex)
        {
            MessageBox.Show($"Не удалось изменить состояние анимации:\n{ex.Message}", "Ошибка анимации",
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
            _isPaused = false;
            PauseButton.Content = "Пауза";
        }
        catch (System.Exception ex)
        {
            MessageBox.Show($"Не удалось остановить анимацию:\n{ex.Message}", "Ошибка анимации",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
