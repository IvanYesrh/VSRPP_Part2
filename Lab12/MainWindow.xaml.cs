using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using Microsoft.Win32;

namespace VSRPP_Part2.Lab12;

public partial class MainWindow : Window
{
    private bool _alternate;
    private bool _updatingSeekSlider;
    private readonly DispatcherTimer _positionTimer;

    public MainWindow()
    {
        InitializeComponent();
        _positionTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(250) };
        _positionTimer.Tick += PositionTimer_Tick;
    }

    private void OpenVideo_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Title = "Выберите видео",
            Filter = "Видео|*.mp4;*.wmv;*.avi;*.mov;*.mkv|Все файлы|*.*"
        };
        if (dialog.ShowDialog() == true)
        {
            _positionTimer.Stop();
            VideoSeekSlider.IsEnabled = false;
            VideoPath.Text = dialog.FileName;
            VideoPosition.Text = "00:00";
            VideoDuration.Text = "00:00";
            Player.Source = new Uri(dialog.FileName);
            Player.Play();
        }
    }

    private void Play_Click(object sender, RoutedEventArgs e) => Player.Play();
    private void Pause_Click(object sender, RoutedEventArgs e) => Player.Pause();

    private void Stop_Click(object sender, RoutedEventArgs e)
    {
        Player.Stop();
        UpdateVideoPosition(TimeSpan.Zero);
    }

    private void Player_MediaOpened(object sender, RoutedEventArgs e)
    {
        if (!Player.NaturalDuration.HasTimeSpan)
            return;

        var duration = Player.NaturalDuration.TimeSpan;
        _updatingSeekSlider = true;
        VideoSeekSlider.Minimum = 0;
        VideoSeekSlider.Maximum = Math.Max(0.1, duration.TotalSeconds);
        VideoSeekSlider.Value = 0;
        VideoSeekSlider.IsEnabled = true;
        _updatingSeekSlider = false;
        VideoDuration.Text = FormatTime(duration);
        _positionTimer.Start();
    }

    private void VideoSeekSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (_updatingSeekSlider || !Player.NaturalDuration.HasTimeSpan)
            return;

        Player.Position = TimeSpan.FromSeconds(VideoSeekSlider.Value);
        VideoPosition.Text = FormatTime(Player.Position);
    }

    private void PositionTimer_Tick(object? sender, EventArgs e)
    {
        if (!Player.NaturalDuration.HasTimeSpan || VideoSeekSlider.IsMouseCaptureWithin)
            return;

        UpdateVideoPosition(Player.Position);
    }

    private void UpdateVideoPosition(TimeSpan position)
    {
        _updatingSeekSlider = true;
        VideoSeekSlider.Value = Math.Clamp(position.TotalSeconds, VideoSeekSlider.Minimum, VideoSeekSlider.Maximum);
        VideoPosition.Text = FormatTime(position);
        _updatingSeekSlider = false;
    }

    private static string FormatTime(TimeSpan time) => $"{(int)time.TotalMinutes:00}:{time.Seconds:00}";

    private void OpenImage_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Title = "Выберите изображение",
            Filter = "Изображения|*.png;*.jpg;*.jpeg;*.bmp;*.gif|Все файлы|*.*"
        };
        if (dialog.ShowDialog() == true)
        {
            Photo.ImageSource = new ImageSourceConverter().ConvertFromString(dialog.FileName) as ImageSource;
            ImagePath.Text = dialog.FileName;
            Photo.Caption = System.IO.Path.GetFileName(dialog.FileName);
        }
    }

    private void ClearImage_Click(object sender, RoutedEventArgs e)
    {
        Photo.ImageSource = null;
        Photo.Caption = "Описание фотографии будет отображено здесь.";
        ImagePath.Text = "Изображение не выбрано";
    }

    private void DrawMode_Click(object sender, RoutedEventArgs e) => DrawingCanvas.EditingMode = InkCanvasEditingMode.Ink;
    private void EraseMode_Click(object sender, RoutedEventArgs e) => DrawingCanvas.EditingMode = InkCanvasEditingMode.EraseByStroke;
    private void EraseAll_Click(object sender, RoutedEventArgs e) => DrawingCanvas.Strokes.Clear();

    private void Color_Click(object sender, RoutedEventArgs e)
    {
        _alternate = !_alternate;
        RectShape.Fill = new SolidColorBrush(_alternate ? Colors.MediumPurple : Colors.CornflowerBlue);
        EllipseShape.Fill = new SolidColorBrush(_alternate ? Colors.Gold : Colors.Coral);
        PolyShape.Fill = new SolidColorBrush(_alternate ? Colors.DeepSkyBlue : Colors.MediumSeaGreen);
    }
}
