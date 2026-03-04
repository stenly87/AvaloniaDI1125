using Avalonia.Controls;
using AvaloniaDI1125.ViewModels;

namespace AvaloniaDI1125.Views;

public partial class MainWindow : Window
{
    public MainWindow(MainWindowViewModel vm)
    {
        InitializeComponent();
        DataContext = vm;
    }
}