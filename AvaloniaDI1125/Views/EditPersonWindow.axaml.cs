using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using AvaloniaDI1125.ViewModels;

namespace AvaloniaDI1125.Views;

public partial class EditPersonWindow : Window
{
    public EditPersonWindow(EditPersonViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}