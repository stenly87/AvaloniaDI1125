using System;
using AvaloniaDI1125.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;

namespace AvaloniaDI1125.ViewModels;

public partial class EditPersonViewModel : ViewModelBase
{
    private readonly IServiceProvider _serviceProvider;

    [ObservableProperty]
    private Person _person;

    public EditPersonViewModel(IServiceProvider serviceProvider, Person person)
    {
        _serviceProvider = serviceProvider;
        _person = person;
    }

    [RelayCommand]
    public void SendToDB()
    {
        var rep = _serviceProvider.GetRequiredService<MySqlPersonRepository>();
        rep.SaveToDB(_person);
    }
}