using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
namespace VSRPP_Part2.Lab9;
public partial class MainWindow:Window
{
 public ObservableCollection<User> Users{get;}=new(); public MainWindow(){InitializeComponent();Users.Add(new User{Name="Мария",Age=24,IsStudent=true});DataContext=this;}
 private void Add_Click(object sender,RoutedEventArgs e){var user=new User{Name="Новый пользователь",Age=18};var dialog=new UserInfoWindow(user){Owner=this};if(dialog.ShowDialog()==true)Users.Add(user);}
 private void Delete_Click(object sender,RoutedEventArgs e){if(UsersList.SelectedItem is User user&&MessageBox.Show($"Удалить профиль {user.Name}?","Подтверждение",MessageBoxButton.YesNo,MessageBoxImage.Question)==MessageBoxResult.Yes)Users.Remove(user);}
}
public sealed class User:INotifyPropertyChanged{string _name="";int _age;bool _student;public string Name{get=>_name;set{_name=value;Changed();}}public int Age{get=>_age;set{_age=value;Changed();}}public bool IsStudent{get=>_student;set{_student=value;Changed();}}public event PropertyChangedEventHandler? PropertyChanged;void Changed([CallerMemberName]string? n=null)=>PropertyChanged?.Invoke(this,new PropertyChangedEventArgs(n));}
