using System.Windows;
using System.Windows.Controls;
namespace VSRPP_Part2.Lab11;
public partial class NoticeControl:UserControl
{
 public static readonly DependencyProperty MessageProperty=DependencyProperty.Register(nameof(Message),typeof(string),typeof(NoticeControl),new PropertyMetadata(string.Empty));
 public string Message{get=>(string)GetValue(MessageProperty);set=>SetValue(MessageProperty,value);}
 public NoticeControl(){InitializeComponent();}
 private void Close_Click(object sender,RoutedEventArgs e)=>Visibility=Visibility.Collapsed;
}
