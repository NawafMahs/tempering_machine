using DaireApplication.Helpers;
using DaireApplication.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DaireApplication.Services;

internal class ModbusResponseParserService : IModbusResponseParserService
{
    public List<ushort> ParseInputValues(byte[] response)
    {
        if (response == null || response.Length < 5)
            throw new ArgumentException("Invalid Modbus response length");

        var result = response.Skip(3).Take(response.Length - 5).ToArray();
        var values = new List<ushort>();

        for (int i = 0; i < result.Length; i += 2)
        {
            values.Add((ushort)((result[i] << 8) | result[i + 1]));
        }

        return values;
    }

    /// <summary>
    /// Converts a 16-bit integer into a list of booleans representing each bit (least significant bit first).
    /// </summary>
    /// <param name="value">The integer value to convert (only lower 16 bits are considered).</param>
    /// <returns>A list of booleans where each element corresponds to a bit (true = 1, false = 0).</returns>
    public IReadOnlyList<bool> ConvertToBitList(int value)
    {
        const int bitCount = 16;

        // Convert to binary string padded to 16 bits, then convert to bool list (LSB first)
        return Convert.ToString(value, 2)
                      .PadLeft(bitCount, '0')     // Ensure 16 bits
                      .Reverse()                  // Reverse to get least significant bit first
                      .Select(bitChar => bitChar == '1')
                      .ToList()
                      .AsReadOnly();              // Return as read-only list for safety
    }
    public bool TryParseInputResponse(
        byte[] response,
        out List<ushort> inputValues,
        out List<bool> brdFlags,
        out List<bool> inputBits)
    {
        inputValues = new();
        brdFlags = new();
        inputBits = new();

        try
        {
            if (response.Length == 1 || response[0] == 0xFF)
                return false;

            var result = response.Skip(3).Take(response.Length - 5).ToArray();

            for (int i = 0; i < result.Length; i += 2)
            {
                inputValues.Add((ushort)((result[i] << 8) | result[i + 1]));
            }

            if (inputValues.Count > 1)
            {
                brdFlags = ConvertToBitList(inputValues[0]).ToList();
                inputBits = ConvertToBitList(inputValues[1]).ToList();
                return true;
            }

            return false;
        }
        catch (Exception ex)
        {
            Logger.Error("Failed to parse Modbus input response", "ModbusResponseParserService", ex);
            return false;
        }
    }
}
