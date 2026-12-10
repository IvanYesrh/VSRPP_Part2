using System.Windows;

namespace VSRPP_Part2.Lab8;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new ViewModel.CommandsViewModel();
    }
}
