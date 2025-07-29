using DaireApplication.DataBase;
using DaireApplication.Services.Recipes;
using DaireApplication.Services.Serial.Interfaces;
using DaireApplication.ViewModels;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DaireApplication.Services.Serial.Implementations;

public class SerialTransmissionService
{
    private readonly ISerialPortService _serialPortService;
    private readonly IModBusMaster _modbus;
    private readonly ConcurrentQueue<SerialRequest> writeQueue = new();
    private readonly ConcurrentQueue<SerialRequest> readQueue = new();
    
    public SerialTransmissionService(ISerialPortService portService, IModBusMaster modbus)
    {
        _serialPortService = portService;
        _modbus = modbus;
    }

    public async Task SendConfigAsync(HoldingRegister reg, List<ConfigrationTable> config, ScreenTable screen)
    {
        if (!_serialPortService.IsConnected)
            return;

        var values = BuildConfigValues(reg, config);
        var data = await _modbus.WriteMultipleRegisters(0, values.ToArray());
        await EnqueueWrite(data, 7);
    }
    public static List<float> BuildConfigValues(
        HoldingRegister holdingRegister,
        List<ConfigrationTable> configrations,
        bool resetOutputs = true)
    {
        var values = new List<float>();

        if (resetOutputs)
        {
            // Resetting outputs
            values.Add(0); // resetError
            values.Add(0); // hvOut
            values.Add(0); // lvOut
            values.Add(-10000); // setTemp1
            values.Add(-10000); // setTemp2
            values.Add(-10000); // setTemp3
            values.Add(-10000); // setTemp4
        }
        else
        {
            // Use current holding register values
            values.Add(holdingRegister.resetError);
            values.Add(holdingRegister.hvOut);
            values.Add(holdingRegister.lvOut);
            values.Add(holdingRegister.motor);
            values.Add(holdingRegister.setTemp1);
            values.Add(holdingRegister.setTemp2);
            values.Add(holdingRegister.setTemp3);
            values.Add(holdingRegister.setTemp4);
        }

        // Add neutral and motor current values
        values.Add((int)(configrations[0].i_neut * 10));
        values.Add((int)(configrations[0].i_mot1 * 10));
        values.Add((int)(configrations[0].i_mot2 * 10));

        // Add values from each configuration
        foreach (var item in configrations)
        {
            values.Add(item.Max * 10);
            values.Add(item.Min * 10);
            values.Add(ConvertToDecimal(item.H_out));
            values.Add(ConvertToDecimal(item.FC_out));
            values.Add(ConvertToDecimal(item.SC_out));
            values.Add(item.FC_Threshold * 10);
            values.Add(item.HeatConRange * 10);
            values.Add(item.kp);
            values.Add(item.ki);
            values.Add(item.kd);
            values.Add(item.kl);
        }

        return values;
    }

    private static float ConvertToDecimal(List<int> bits)
    {
        // Example conversion
        return Convert.ToInt32(string.Join("", bits), 2);
    }
    private async Task<byte[]> EnqueueWrite(byte[] request, int expectedLength)
    {
        var completionSource = new TaskCompletionSource<byte[]>();

        writeQueue.Enqueue(new SerialRequest
        {
            Type = SerialRequest.RequestType.Write,
            Data = request,
            ExpectedLength = expectedLength,
            Completion = completionSource
        });

        return await completionSource.Task;
    }

}
public class SerialRequest
{
    public enum RequestType { Read, Write }

    public RequestType Type { get; set; }
    public byte[] Data { get; set; } = Array.Empty<byte>();
    public int ExpectedLength { get; set; }
    public TaskCompletionSource<byte[]> Completion { get; set; } = new();
}
