using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

namespace VSRPP_Part2.Lab7;
public partial class MainWindow : Window { public MainWindow() { InitializeComponent(); DataContext = new MainViewModel(); } }
public sealed class MainViewModel : INotifyPropertyChanged
{
 string _name=""; int _age; bool _student;
 public string Name { get=>_name; set { _name=value; OnChanged(); CommandManager.InvalidateRequerySuggested(); } }
 public int Age { get=>_age; set { _age=Math.Clamp(value,0,100); OnChanged(); OnChanged(nameof(AgeText)); OnChanged(nameof(CanReset)); CommandManager.InvalidateRequerySuggested(); } }
 public bool IsStudent { get=>_student; set { _student=value; OnChanged(); OnChanged(nameof(StudentText)); } }
 public string AgeText=>$"Возраст: {Age}"; public string StudentText=>IsStudent?"Студент":"Не студент"; public bool CanReset=>Age>0;
 public ICommand ClearCommand {get;} public ICommand SaveCommand {get;} public ICommand ResetAgeCommand {get;}
 public MainViewModel(){ ClearCommand=new RelayCommand(_=>{Name="";Age=0;IsStudent=false;}); SaveCommand=new RelayCommand(_=>MessageBox.Show($"Имя: {Name}\nВозраст: {Age}\nСтатус: {StudentText}","Профиль"),_=>!string.IsNullOrWhiteSpace(Name)); ResetAgeCommand=new RelayCommand(_=>Age=0,_=>Age>0); }
 public event PropertyChangedEventHandler? PropertyChanged; void OnChanged([CallerMemberName]string? n=null)=>PropertyChanged?.Invoke(this,new PropertyChangedEventArgs(n));
}
public sealed class RelayCommand(Action<object?> execute, Predicate<object?>? canExecute=null):ICommand { public bool CanExecute(object? p)=>canExecute?.Invoke(p)??true; public void Execute(object? p)=>execute(p); public event EventHandler? CanExecuteChanged { add=>CommandManager.RequerySuggested+=value; remove=>CommandManager.RequerySuggested-=value; } }
