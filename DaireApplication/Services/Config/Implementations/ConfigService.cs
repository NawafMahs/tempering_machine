using DaireApplication.DataBase;
using DaireApplication.Services.Config.Interfaces;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace DaireApplication.Services.Config.Implementations;

public class ConfigService : IConfigService
{
    public List<ConfigrationTable> ReadConfigurations()
    {
        // Example: read from file, database, or static setup
        string filePath = DataPathManager.GetDataFilePath("Configration.csv");
        List<ConfigrationTable> configrations = new List<ConfigrationTable>();

        if (File.Exists(filePath))
        {
            using StreamReader reader = new(filePath);
            string header = reader.ReadLine();
            while (!reader.EndOfStream)
            {
                string[] columns = reader.ReadLine().Split(',');
                configrations.Add(new ConfigrationTable
                {
                    Id = int.Parse(columns[0]),
                    Max = int.Parse(columns[1]),
                    Min = int.Parse(columns[2]),
                    H_out = columns[3].Split('|', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList(),
                    FC_out = columns[4].Split('|', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList(),
                    SC_out = columns[5].Split('|', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList(),
                    kp = int.Parse(columns[6]),
                    ki = int.Parse(columns[7]),
                    kd = int.Parse(columns[8]),
                    kl = int.Parse(columns[9]),
                    name = columns[10],
                    i_neut = float.Parse(columns[11]),
                    i_mot1 = float.Parse(columns[12]),
                    i_mot2 = float.Parse(columns[13]),
                    FC_Threshold = float.Parse(columns[14]),
                    HeatConRange = float.Parse(columns[15]),
                });
            }
            return configrations;
        }
        return null;
    }
}
