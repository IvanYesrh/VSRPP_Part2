using System.Windows;
namespace VSRPP_Part2.Lab11;
public partial class MainWindow:Window
{
 public MainWindow(){InitializeComponent();}
 private void Window_Drag(object sender,System.Windows.Input.MouseButtonEventArgs e){if(e.LeftButton==System.Windows.Input.MouseButtonState.Pressed)DragMove();}
 private void Minimize_Click(object sender,RoutedEventArgs e)=>WindowState=WindowState.Minimized;
 private void Close_Click(object sender,RoutedEventArgs e)=>Close();
}
