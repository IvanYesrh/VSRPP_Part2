using System.Windows;
namespace VSRPP_Part2.Lab9;
public partial class UserInfoWindow:Window
{
 public UserInfoWindow(User user){InitializeComponent();DataContext=user;}
 private void Save_Click(object sender,RoutedEventArgs e){if(DataContext is User user&&string.IsNullOrWhiteSpace(user.Name)){MessageBox.Show("Введите имя пользователя.","Проверка",MessageBoxButton.OK,MessageBoxImage.Warning);return;}DialogResult=true;}
}
