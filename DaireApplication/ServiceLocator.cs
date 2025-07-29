using DaireApplication.Helpers;
using DaireApplication.Services;
using DaireApplication.Services.Config.Implementations;
using DaireApplication.Services.Config.Interfaces;
using DaireApplication.Services.MotorControl;
using DaireApplication.Services.Recipes;
using DaireApplication.Services.Serial.Implementations;
using DaireApplication.Services.Serial.Interfaces;
using DaireApplication.Services.Temperature.Implementations;
using DaireApplication.Services.Temperature.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace DaireApplication;

//public static class ServiceLocator
//{
//    public static IServiceProvider? Provider { get; private set; }

//    public static void ConfigureServices()
//    {
//        var services = new ServiceCollection();

//        // Register your services here
//        services.AddSingleton<ISerialPortService, SerialPortService>();
//        services.AddSingleton<IMappingReaderService, MappingReaderService>();
//        services.AddSingleton<ModbusService>();
//        services.AddSingleton<ISerialPortService, SerialPortService>();
//        services.AddSingleton<IMotorControlService, MotorControlService>();
//        services.AddSingleton<IChocolateRecipeService, ChocolateRecipeService>();
//        services.AddSingleton<ITemperatureControlService, TemperatureControlService>();
//        Logger.Info("IMappingReaderService registered as singleton", "ServiceLocator");
//        Logger.Info("ModbusService registered as singleton", "ServiceLocator");

//        Provider = services.BuildServiceProvider();
//        Logger.Info("Service provider built successfully", "ServiceLocator");
//    }

//    public static T Get<T>() where T : notnull
//    {
//        if (Provider == null)
//        {
//            var error = "ServiceLocator has not been configured. Call ConfigureServices() first.";
//            Logger.Error(error, "ServiceLocator");
//            throw new InvalidOperationException(error);
//        }

//        try
//        {
//            var service = Provider.GetRequiredService<T>();
//            Logger.Debug($"Retrieved service: {typeof(T).Name}", "ServiceLocator");
//            return service;
//        }
//        catch (InvalidOperationException ex)
//        {
//            var error = $"Service of type {typeof(T).Name} is not registered in the service container.";
//            Logger.Error(error, "ServiceLocator", ex);
//            throw new InvalidOperationException(error, ex);
//        }
//    }
//}

