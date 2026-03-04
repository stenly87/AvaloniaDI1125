using System;
using AvaloniaDI1125.Views;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;

namespace AvaloniaDI1125.ViewModels;


public partial class MainWindowViewModel : ViewModelBase
{
    private readonly IServiceProvider _serviceProvider;
    public string Greeting { get; } = "Вьюмодель подгружена из контейнера зависимостей!";

    public MainWindowViewModel(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    [RelayCommand]
    public void OpenEditor()
    {
        // я хочу передать в vm объект Person
        // это геморройная часть
        Person p = new Person();
        var vm = ActivatorUtilities.CreateInstance<EditPersonViewModel>(_serviceProvider, p); 
        var win = ActivatorUtilities.CreateInstance<EditPersonWindow>(_serviceProvider, vm);
        win.Show();
    }
}

public class Person
{
    public string Name { get; set; } = "Афоня";
}