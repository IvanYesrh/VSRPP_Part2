using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace VSRPP_Part2.Lab12;

public partial class ImageCaptionControl : UserControl
{
    public static readonly DependencyProperty ImageSourceProperty = DependencyProperty.Register(nameof(ImageSource), typeof(ImageSource), typeof(ImageCaptionControl));
    public static readonly DependencyProperty CaptionProperty = DependencyProperty.Register(nameof(Caption), typeof(string), typeof(ImageCaptionControl), new PropertyMetadata(string.Empty));

    public ImageSource? ImageSource { get => (ImageSource?)GetValue(ImageSourceProperty); set => SetValue(ImageSourceProperty, value); }
    public string Caption { get => (string)GetValue(CaptionProperty); set => SetValue(CaptionProperty, value); }

    public ImageCaptionControl() => InitializeComponent();
}
