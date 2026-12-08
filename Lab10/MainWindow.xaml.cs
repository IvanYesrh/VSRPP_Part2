using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;
namespace VSRPP_Part2.Lab10;
public partial class MainWindow:Window
{
 public MainWindow(){InitializeComponent();Dot.RenderTransform=new MatrixTransform();}
 private void Start_Click(object sender,RoutedEventArgs e){((Storyboard)Resources["Motion"]).Begin(this,true);}
 private void Stop_Click(object sender,RoutedEventArgs e){((Storyboard)Resources["Motion"]).Stop(this);}
}
