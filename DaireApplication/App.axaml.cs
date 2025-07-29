using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using AvaloniaApplication1.ViewModels;
using DaireApplication.DataBase;
using DaireApplication.Factories;
using DaireApplication.Factories.Interfaces;
using DaireApplication.Helpers;
using DaireApplication.Loops;
using DaireApplication.Services;
using DaireApplication.Services.Config.Implementations;
using DaireApplication.Services.Config.Interfaces;
using DaireApplication.Services.Errors;
using DaireApplication.Services.Grid;
using DaireApplication.Services.Interfaces;
using DaireApplication.Services.Motors.Implementations;
using DaireApplication.Services.Motors.Interfaces;
using DaireApplication.Services.Recipes;
using DaireApplication.Services.Serial.Implementations;
using DaireApplication.Services.Serial.Interfaces;
using DaireApplication.Services.Temperature.Implementations;
using DaireApplication.Services.Temperature.Interfaces;
using DaireApplication.Services.Threading.Implementations;
using DaireApplication.Services.Threading.Interfaces;
using DaireApplication.Services.Timers.Implementations;
using DaireApplication.Services.Timers.Interfacase;
using DaireApplication.ViewModels;
using DaireApplication.Views;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace DaireApplication;

public partial class App : Application
{
    private IHost _host;

    public override void Initialize()
    {

        AvaloniaXamlLoader.Load(this);

        _host = Host.CreateDefaultBuilder().ConfigureServices(services =>
        {
            services.AddSingleton<IErrorService, ErrorService>();
            services.AddSingleton<IPortMonitorService, PortMonitorService>();
            services.AddSingleton<ISerialPortService, SerialPortService>();
            services.AddSingleton<IUIUpdaterFactory, UIUpdaterFactory>();
            services.AddSingleton<IUIUpdater, UIUpdater>();
            services.AddSingleton<MainWindow>();
            services.AddSingleton<IModBusMaster, ModBusMaster>();
            services.AddSingleton<SerialThreadLoop>();
            services.AddSingleton<IMappingReaderService, MappingReaderService>();
            services.AddSingleton<IModbusResponseParserService, ModbusResponseParserService>();
            services.AddSingleton<ITemperatureService, TemperatureService>();
            services.AddSingleton<ISerialWriter, SerialWriter>();
            services.AddSingleton<IPreHeatingService, PreHeatingService>();
            services.AddSingleton<IGridErrorCheckerService, GridErrorCheckerService>();
            services.AddSingleton<IErrorSettingsProvider, ErrorSettingsProvider>();
            services.AddSingleton<IScreenService, ScreenService>();
            services.AddSingleton<ScreenTable>();
            services.AddSingleton<IThreadManager, ThreadManager>();
            services.AddSingleton<IModbusService, ModbusService>();
            services.AddSingleton<IMixerMotorService, MixerMotorService>();
            services.AddSingleton<ITemperatureCheckService, TemperatureCheckService>();
            services.AddSingleton<IMotorBlinkingService, MotorBlinkingService>();
            services.AddSingleton<IFountainMotorService, FountainMotorService>();
            // Register MachineTable as singleton
            services.AddSingleton<MachineTable>();


            services.AddScoped<IFountainTimerService, FountainTimerService>();
            services.AddScoped<ITimerManager, TimerManager>();

            // Register RecipeTimerService with factory to provide dependencies
            services.AddScoped<IRecipeTimerService>(serviceProvider =>
            {
                var machine = serviceProvider.GetRequiredService<MachineTable>();
                return new RecipeTimerService(machine);
            });

            // Register UnifiedTimerService with factory to provide dependencies
            services.AddScoped<IUnifiedTimerService>(serviceProvider =>
            {
                var timerManager = serviceProvider.GetRequiredService<ITimerManager>();
                var machine = serviceProvider.GetRequiredService<MachineTable>();
                return new UnifiedTimerService(timerManager, machine);
            });
        })
        .Build();

        Logger.LogApplicationStart();

        // Test log to make sure logging is working
        Logger.Info("?? LOGGING SYSTEM IS WORKING! If you see this message, everything is set up correctly!", "Test");
    }
    public override void OnFrameworkInitializationCompleted()
    {
        // Migrate CSV files by adding missing columns with default values
        DataBase.DataPathManager.MigrateCsvFiles();

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            // Resolve MainWindow using Dependency Injection
            var mainWindow = _host.Services.GetRequiredService<MainWindow>();
            desktop.MainWindow = mainWindow;

            Logger.Info("MainWindow created successfully", "Application");
        }

        base.OnFrameworkInitializationCompleted();
    }


}