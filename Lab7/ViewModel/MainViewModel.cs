using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using VSRPP_Part2.Lab7.Model;

namespace VSRPP_Part2.Lab7.ViewModel;

public sealed class MainViewModel : INotifyPropertyChanged
{
    private readonly User _user = new();

    public string Name
    {
        get => _user.Name;
        set
        {
            if (_user.Name == value) return;
            _user.Name = value;
            OnPropertyChanged();
            CommandManager.InvalidateRequerySuggested();
        }
    }

    public int Age
    {
        get => _user.Age;
        set
        {
            var age = Math.Clamp(value, 0, 100);
            if (_user.Age == age) return;
            _user.Age = age;
            OnPropertyChanged();
            OnPropertyChanged(nameof(AgeText));
            OnPropertyChanged(nameof(CanReset));
            CommandManager.InvalidateRequerySuggested();
        }
    }

    public bool IsStudent
    {
        get => _user.IsStudent;
        set
        {
            if (_user.IsStudent == value) return;
            _user.IsStudent = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(StudentText));
        }
    }

    public string AgeText => $"Возраст: {Age}";
    public string StudentText => IsStudent ? "Студент" : "Не студент";
    public bool CanReset => Age > 0;

    public ICommand ClearCommand { get; }
    public ICommand SaveCommand { get; }
    public ICommand ResetAgeCommand { get; }

    public MainViewModel()
    {
        ClearCommand = new RelayCommand(_ =>
        {
            Name = string.Empty;
            Age = 0;
            IsStudent = false;
        });
        SaveCommand = new RelayCommand(
            _ => MessageBox.Show($"Имя: {Name}\nВозраст: {Age}\nСтатус: {StudentText}", "Профиль"),
            _ => !string.IsNullOrWhiteSpace(Name));
        ResetAgeCommand = new RelayCommand(_ => Age = 0, _ => Age > 0);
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
