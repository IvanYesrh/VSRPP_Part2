using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.Win32;
namespace VSRPP_Part2.Lab12;
public partial class MainWindow:Window
{
 bool _alternate;
 public MainWindow(){InitializeComponent();}
 private void OpenVideo_Click(object sender,RoutedEventArgs e){var d=new OpenFileDialog{Title="Выберите видео",Filter="Видео|*.mp4;*.wmv;*.avi;*.mov;*.mkv|Все файлы|*.*"};if(d.ShowDialog()==true){Player.Source=new Uri(d.FileName);VideoPath.Text=d.FileName;Player.Play();}}
 private void Play_Click(object sender,RoutedEventArgs e)=>Player.Play();private void Pause_Click(object sender,RoutedEventArgs e)=>Player.Pause();private void Stop_Click(object sender,RoutedEventArgs e)=>Player.Stop();
 private void OpenImage_Click(object sender,RoutedEventArgs e){var d=new OpenFileDialog{Title="Выберите изображение",Filter="Изображения|*.png;*.jpg;*.jpeg;*.bmp;*.gif|Все файлы|*.*"};if(d.ShowDialog()==true){Photo.ImageSource=new ImageSourceConverter().ConvertFromString(d.FileName) as ImageSource;ImagePath.Text=d.FileName;}}
 private void ClearImage_Click(object sender,RoutedEventArgs e){Photo.ImageSource=null;ImagePath.Text="Изображение не выбрано";}
 private void DrawMode_Click(object sender,RoutedEventArgs e)=>DrawingCanvas.EditingMode=InkCanvasEditingMode.Ink;private void EraseMode_Click(object sender,RoutedEventArgs e)=>DrawingCanvas.EditingMode=InkCanvasEditingMode.EraseByStroke;private void EraseAll_Click(object sender,RoutedEventArgs e)=>DrawingCanvas.Strokes.Clear();
 private void Color_Click(object sender,RoutedEventArgs e){_alternate=!_alternate;RectShape.Fill=new SolidColorBrush(_alternate?Colors.MediumPurple:Colors.CornflowerBlue);EllipseShape.Fill=new SolidColorBrush(_alternate?Colors.Gold:Colors.Coral);PolyShape.Fill=new SolidColorBrush(_alternate?Colors.DeepSkyBlue:Colors.MediumSeaGreen);}
}
