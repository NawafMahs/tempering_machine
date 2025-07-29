using DaireApplication.Helpers;
using DaireApplication.Loops;
using DaireApplication.Services.Motors.Interfaces;
using DaireApplication.Services.Recipes;
using DaireApplication.Services.Serial.Interfaces;
using DaireApplication.Services.Temperature.Interfaces;
using DaireApplication.Services.Threading.Interfaces;
using DaireApplication.Views;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DaireApplication.Services.Threading.Implementations;

internal class ThreadManager : IThreadManager
{
    private readonly SerialThreadLoop _serialThreadLoop;
    private readonly IServiceProvider _serviceProvider;
    private CancellationTokenSource _cts = new();
    private readonly IMixerMotorService _mixerMotorService;
    private readonly IFountainMotorService _fountainMotorService;
    public ThreadManager(SerialThreadLoop serialThreadLoop, IServiceProvider serviceProvider, IMixerMotorService mixerMotorService, IFountainMotorService fountainMotor)
    {
        _serialThreadLoop = serialThreadLoop;
        _serviceProvider = serviceProvider;
        _mixerMotorService = mixerMotorService;
        _fountainMotorService = fountainMotor;
    }

    private List<Task> _runningTasks = new();

    public void StartAll(MainWindow context)
    {
        _cts = new CancellationTokenSource();

        _runningTasks.Add(Task.Run(() => _serialThreadLoop.SendViaSerial(context)));
        _runningTasks.Add(Task.Run(() => context.MonitorPortsLoop()));
        _runningTasks.Add(Task.Run(() => ScreenLoop.Screen(context)));
        _runningTasks.Add(Task.Run(() => TouchLoop.Touch(context)));
        _runningTasks.Add(Task.Run(() => CheckInterNetLoop.CheckInterNet(context)));
        _runningTasks.Add(Task.Run(() => InteractiveUILoop.Flashing(context, _mixerMotorService, _fountainMotorService)));
    }

    public async Task StopAllAsync()
    {
        _cts.Cancel();

        try
        {
            await Task.WhenAll(_runningTasks);
        }
        catch (OperationCanceledException)
        {
            // Expected
        }
        catch (Exception ex)
        {
            Logger.Error("Error while stopping tasks", string.Empty, ex);
        }
    }
}
