using DaireApplication.DataBase;
using DaireApplication.Services.Recipes;
using DaireApplication.Services.Serial.Interfaces;
using DaireApplication.ViewModels;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DaireApplication.State;

public class SerialState
{
    public HoldingRegister HoldingRegister { get; set; } = new();
    public List<ConfigrationTable> Configurations { get; set; } = new();
    public bool ReSendHolding { get; set; }
    public bool SendConfig { get; set; }
    public bool RestBoard { get; set; }
    public bool DontResetOutputs { get; set; }
    public ushort SendingTimeMs { get; set; }
    public IModBusMaster ModBusMaster { get; set; } = default!;
    public byte[]? InputResponse { get; set; }
    public TaskCompletionSource<bool>? WriteCompletionSource { get; set; }

    // 🔥 Add this field:
    public bool SerialThreadRunning { get; set; }
    public ScreenTable ScreenData { get; set; } = new();
    public ScreenTable ScreenService { get; set; } = new();
    public ISerialPortService SerialPortService { get; set; } = default!;
}

