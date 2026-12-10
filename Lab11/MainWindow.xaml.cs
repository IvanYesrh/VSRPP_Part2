using System.Collections;
using System.Windows;
using System.Windows.Media;
namespace VSRPP_Part2.Lab11;
public partial class MainWindow:Window
{
 public MainWindow(){InitializeComponent();}
 private void Window_Drag(object sender,System.Windows.Input.MouseButtonEventArgs e){if(e.LeftButton==System.Windows.Input.MouseButtonState.Pressed)DragMove();}
 private void Minimize_Click(object sender,RoutedEventArgs e)=>WindowState=WindowState.Minimized;
 private void Close_Click(object sender,RoutedEventArgs e)=>Close();
 private void Window_Loaded(object sender,RoutedEventArgs e)
 {
  TreeReport.Text = $"Подсчёт дерева (узлы без самого корня): окно — логических {CountLogical(this)}, визуальных {CountVisual(this)}; уведомление — логических {CountLogical(Notice)}, визуальных {CountVisual(Notice)}. Для проверки используйте Live Visual Tree / Snoop.";
 }
 private static int CountVisual(DependencyObject root)
 {
  int count = 0;
  for (int i = 0; i < VisualTreeHelper.GetChildrenCount(root); i++)
  {
   var child = VisualTreeHelper.GetChild(root, i);
   count++;
   count += CountVisual(child);
  }
  return count;
 }
 private static int CountLogical(DependencyObject root)
 {
  int count = 0;
  foreach (var child in LogicalTreeHelper.GetChildren(root))
  {
   if (child is DependencyObject dependencyChild)
   {
    count++;
    count += CountLogical(dependencyChild);
   }
  }
  return count;
 }
}
