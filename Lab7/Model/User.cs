using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace VSRPP_Part2.Lab7.Model;

public sealed class User : INotifyPropertyChanged
{
    private string _name = string.Empty;
    private int _age;
    private bool _isStudent;

    public string Name
    {
        get => _name;
        set { if (_name == value) return; _name = value; OnPropertyChanged(); }
    }

    public int Age
    {
        get => _age;
        set { if (_age == value) return; _age = value; OnPropertyChanged(); }
    }

    public bool IsStudent
    {
        get => _isStudent;
        set { if (_isStudent == value) return; _isStudent = value; OnPropertyChanged(); }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
