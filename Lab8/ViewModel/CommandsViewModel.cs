using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using Microsoft.Win32;
using VSRPP_Part2.Lab8.Model;

namespace VSRPP_Part2.Lab8.ViewModel;

public sealed class CommandsViewModel : INotifyPropertyChanged
{
    private readonly User _user = new();
    private string _url = "https://dotnet.microsoft.com/";
    private string _path = "Файл не выбран";

    public string Name { get => _user.Name; set { if (_user.Name == value) return; _user.Name = value; OnPropertyChanged(); CommandManager.InvalidateRequerySuggested(); } }
    public int Age { get => _user.Age; set { if (_user.Age == value) return; _user.Age = value; OnPropertyChanged(); } }
    public bool IsStudent { get => _user.IsStudent; set { if (_user.IsStudent == value) return; _user.IsStudent = value; OnPropertyChanged(); } }
    public string Url { get => _url; set { if (_url == value) return; _url = value; OnPropertyChanged(); CommandManager.InvalidateRequerySuggested(); } }
    public string SelectedFilePath { get => _path; set { if (_path == value) return; _path = value; OnPropertyChanged(); } }

    public ICommand ShowInfoCommand { get; }
    public ICommand DeleteUserCommand { get; }
    public ICommand ShowDialogCommand { get; }
    public ICommand OpenLinkCommand { get; }

    public CommandsViewModel()
    {
        ShowInfoCommand = new RelayCommand(
            _ => MessageBox.Show(
                $"Имя: {Name}\nВозраст: {Age} лет\nСтатус: {(IsStudent ? "студент" : "не студент")}\nВыбранный файл: {SelectedFilePath}\nСсылка: {Url}",
                "Информация о пользователе"),
            _ => !string.IsNullOrWhiteSpace(Name));
        DeleteUserCommand = new RelayCommand(parameter =>
        {
            var deletedName = parameter?.ToString() ?? Name;
            Name = string.Empty;
            Age = 0;
            IsStudent = false;
            MessageBox.Show($"Данные пользователя «{deletedName}» очищены.");
        });
        ShowDialogCommand = new RelayCommand(_ =>
        {
            var dialog = new OpenFileDialog { Title = "Выберите файл" };
            if (dialog.ShowDialog() == true) SelectedFilePath = dialog.FileName;
        });
        OpenLinkCommand = new RelayCommand(parameter =>
        {
            if (Uri.TryCreate(parameter?.ToString(), UriKind.Absolute, out var uri) &&
                (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
                Process.Start(new ProcessStartInfo(uri.AbsoluteUri) { UseShellExecute = true });
            else
                MessageBox.Show("Введите корректный адрес http или https.");
        }, parameter => Uri.TryCreate(parameter?.ToString(), UriKind.Absolute, out var uri) &&
                        (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps));
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}

public sealed class RelayCommand(Action<object?> execute, Predicate<object?>? canExecute = null) : ICommand
{
    public bool CanExecute(object? parameter) => canExecute?.Invoke(parameter) ?? true;
    public void Execute(object? parameter) => execute(parameter);
    public event EventHandler? CanExecuteChanged
    {
        add => CommandManager.RequerySuggested += value;
        remove => CommandManager.RequerySuggested -= value;
    }
}
