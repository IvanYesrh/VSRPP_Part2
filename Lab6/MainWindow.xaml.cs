using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Data;

namespace VSRPP_Part2.Lab6;

public partial class MainWindow : Window
{
    public ObservableCollection<Person> People { get; } = new();
    public MainWindow()
    {
        InitializeComponent();
        People.Add(new Person { Name = "Анна", Age = 21, IsActive = true });
        People.Add(new Person { Name = "Иван", Age = 34, IsActive = false });
        DataContext = this;
    }
    private void Add_Click(object sender, RoutedEventArgs e) => People.Add(new Person { Name = $"Пользователь {People.Count + 1}", Age = 18, IsActive = true });
}

public sealed class Person : INotifyPropertyChanged
{
    string _name = "Новый пользователь"; int _age; bool _active;
    public string Name { get => _name; set { _name = value; Changed(); } }
    public int Age { get => _age; set { _age = value; Changed(); } }
    public bool IsActive { get => _active; set { _active = value; Changed(); } }
    public event PropertyChangedEventHandler? PropertyChanged;
    void Changed([CallerMemberName] string? name = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}

public sealed class ActiveTextConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture) => value is true ? "Активен" : "Неактивен";
    public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture) => Binding.DoNothing;
}
