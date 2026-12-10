using System.Windows;
using System.Windows.Media;

namespace VSRPP_Part2.Lab10;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        // MatrixAnimationUsingPath анимирует это преобразование вдоль PathGeometry.
        Dot.RenderTransform = new MatrixTransform();
    }
}
