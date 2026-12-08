using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using Microsoft.Win32;

namespace VSRPP_Part2.Lab8;
public partial class MainWindow : Window { public MainWindow(){InitializeComponent();DataContext=new CommandsViewModel();} }
public sealed class CommandsViewModel:INotifyPropertyChanged
{
 string _name="Алексей",_url="https://dotnet.microsoft.com/"; int _age=20; bool _student=true; string _path="Файл не выбран";
 public string Name{get=>_name;set{_name=value;Changed();CommandManager.InvalidateRequerySuggested();}}
 public int Age{get=>_age;set{_age=value;Changed();}}
 public bool IsStudent{get=>_student;set{_student=value;Changed();}}
 public string Url{get=>_url;set{_url=value;Changed();}}
 public string SelectedFilePath{get=>_path;set{_path=value;Changed();}}
 public ICommand ShowInfoCommand{get;} public ICommand DeleteUserCommand{get;} public ICommand ShowDialogCommand{get;} public ICommand OpenLinkCommand{get;}
 public CommandsViewModel(){ShowInfoCommand=new RelayCommand(_=>MessageBox.Show($"{Name}, {Age} лет, {(IsStudent?"студент":"не студент")}","Пользователь"),_=>!string.IsNullOrWhiteSpace(Name)); DeleteUserCommand=new RelayCommand(p=>{var deleted=p?.ToString()??Name;Name="";Age=0;IsStudent=false;MessageBox.Show($"Данные пользователя «{deleted}» очищены.");}); ShowDialogCommand=new RelayCommand(_=>{var d=new OpenFileDialog{Title="Выберите файл"};if(d.ShowDialog()==true)SelectedFilePath=d.FileName;}); OpenLinkCommand=new RelayCommand(p=>{var address=p?.ToString();if(Uri.TryCreate(address,UriKind.Absolute,out var uri)&&(uri.Scheme=="https"||uri.Scheme=="http")) Process.Start(new ProcessStartInfo(uri.AbsoluteUri){UseShellExecute=true}); else MessageBox.Show("Введите корректный адрес http или https.");},p=>Uri.TryCreate(p?.ToString(),UriKind.Absolute,out var u)&&(u.Scheme=="http"||u.Scheme=="https"));}
 public event PropertyChangedEventHandler? PropertyChanged;void Changed([CallerMemberName]string? n=null)=>PropertyChanged?.Invoke(this,new PropertyChangedEventArgs(n));
}
public sealed class RelayCommand(Action<object?> run,Predicate<object?>? can=null):ICommand{public bool CanExecute(object? p)=>can?.Invoke(p)??true;public void Execute(object? p)=>run(p);public event EventHandler? CanExecuteChanged{add=>CommandManager.RequerySuggested+=value;remove=>CommandManager.RequerySuggested-=value;}}
