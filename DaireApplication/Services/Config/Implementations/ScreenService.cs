using DaireApplication.DataBase;
using DaireApplication.Services.Config.Interfaces;
using System;
using System.Collections.Generic;
using System.IO;

namespace DaireApplication.Services.Config.Implementations;

internal class ScreenService : IScreenService
{
    public List<ScreenTable> ReadScreens()
    {
        try
        {
            string filePath = DataPathManager.GetDataFilePath("Screen.csv");

            if (!File.Exists(filePath))
                return null;

            string[] lines = File.ReadAllLines(filePath);
            List<ScreenTable> screens = new();

            for (int i = 1; i < lines.Length; i++)
            {
                string[] columns = lines[i].Split(',');

                if (columns.Length < 8)
                    continue;

                screens.Add(new ScreenTable
                {
                    Id = int.Parse(columns[0]),
                    brightness = int.Parse(columns[1]),
                    dimSec = float.Parse(columns[2]),
                    offSec = float.Parse(columns[3]),
                    port = columns[4],
                    boundRate = int.Parse(columns[5]),
                    stopBits = int.Parse(columns[6]),
                    parity = int.Parse(columns[7]),
                    sendingTime = int.Parse(columns[8]),
                    warningLimit = double.Parse(columns[9]),
                    errorLimit = double.Parse(columns[10]),
                });
            }

            return screens;
        }
        catch (Exception)
        {
            return null;
        }
    }
}

