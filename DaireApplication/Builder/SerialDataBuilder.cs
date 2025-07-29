using DaireApplication.DataBase;
using DaireApplication.ViewModels;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;

namespace DaireApplication.Builder;

public static class SerialDataBuilder
{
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
        return (float)(Convert.ToInt32(string.Join("", bits), 2));
    }
}
