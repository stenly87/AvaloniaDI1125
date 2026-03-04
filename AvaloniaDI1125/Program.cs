using Avalonia;
using System;
using AvaloniaDI1125.Models;
using AvaloniaDI1125.ViewModels;
using AvaloniaDI1125.Views;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace AvaloniaDI1125;

sealed class Program
{
    // Initialization code. Don't use any Avalonia, third-party APIs or any
    // SynchronizationContext-reliant code before AppMain is called: things aren't initialized
    // yet and stuff might break.
    [STAThread]
    public static void Main(string[] args)
    {
        var host = Host.CreateDefaultBuilder()
            .ConfigureAppConfiguration((hostingContext, config) =>
            {
                config.SetBasePath(AppContext.BaseDirectory).AddJsonFile("appsettings.json").AddEnvironmentVariables();
            })
            .ConfigureServices((context, service) =>
        {
            //AddTransient - означает, что будет создан новый 
            // экземпляр при каждом запросе этого типа
            service.Configure<DatabaseSettings>(context.Configuration.GetSection("DatabaseSettings"));
            service.AddTransient<MainWindow>();
            service.AddTransient<MainWindowViewModel>();
            service.AddTransient<EditPersonViewModel>();
            service.AddTransient<EditPersonWindow>();
            service.AddTransient<MySqlPersonRepository>();

            //AddSingleton - означает, что тип данных будет иметь один экземпляр
            //AddScoped - один экземпляр на сессию (в десктопе работает только если вручную эту сессию указывать, в целом в десктопе не нужен)
        }).Build();
        
        BuildAvaloniaApp(host.Services)
            .StartWithClassicDesktopLifetime(args);
    }

    // Avalonia configuration, don't remove; also used by visual designer.
    public static AppBuilder BuildAvaloniaApp(IServiceProvider hostServices)
        => AppBuilder.Configure(() => new App(hostServices))
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace();
}