using DaireApplication.Services.Serial.Interfaces;
using Microsoft.Extensions.Hosting;
using System.Threading;
using System.Threading.Tasks;

namespace DaireApplication.Services.Serial.Implementations;

//public class SerialMonitorService : BackgroundService
//{
//    private readonly ISerialPortService _serialService;

//    public SerialMonitorService(ISerialPortService serialService)
//    {
//        _serialService = serialService;
//    }

//    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
//    {
//        while (!stoppingToken.IsCancellationRequested)
//        {
//            _serialService.MonitorPorts();
//            await Task.Delay(1000, stoppingToken); // adjustable delay
//        }
//    }
//}
