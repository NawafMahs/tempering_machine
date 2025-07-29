using DaireApplication.DataBase;
using DaireApplication.Loops;
using DaireApplication.Services.Recipes;
using DaireApplication.Services.Serial.Interfaces;
using System;
using System.Collections.Concurrent;
using System.Threading.Tasks;

namespace DaireApplication.Context;

public class SerialLoopContext
{
    public ScreenTable ScreenData { get; set; }
    public ISerialPortService SerialPortService { get; set; }
    public IModBusMaster ModBusMaster { get; set; }
    public ConcurrentQueue<SerialRequest> ReadQueue { get; set; }
    public ConcurrentQueue<SerialRequest> WriteQueue { get; set; }
    public Func<SerialRequest, byte[], int, int, Task<byte[]>> KeepSendingScenario { get; set; }
    public bool SerialThreadRunning { get; set; }
}


