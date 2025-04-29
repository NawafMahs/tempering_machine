using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace DaireApplication.DataBase;

public class ConfigrationTable
{
    public int Id { get; set; }
    public int Max { get; set; } = 0;
    public int Min { get; set; } = 0;
    public List<int> H_out { get; set; } = new();
    public List<int> C_out { get; set; } = new();
    public int kp { get; set; } = 0;
    public int ki { get; set; } = 0;
    public int kd { get; set; } = 0;
    public int kl { get; set; } = 0;
    public string name { get; set; } = "";
    public int i_neut { get; set; } = 0;
    public int i_mot1 { get; set; } = 0;
    public int i_mot2 { get; set; } = 0;


    public List<ConfigrationTable> ReadConfigrations()
    {
        string filePath = "Configration.csv";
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
                    C_out = columns[4].Split('|', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList(),
                    kp = int.Parse(columns[5]),
                    ki = int.Parse(columns[6]),
                    kd = int.Parse(columns[7]),
                    kl = int.Parse(columns[8]),
                    name=columns[9],
                    i_neut= int.Parse(columns[10]),
                    i_mot1= int.Parse(columns[11]),
                    i_mot2= int.Parse(columns[12]),
                });
            }
            return configrations;
        }
        return null;
    }

    public int GetMaxId()
    {
        string filePath = "Configration.csv";
        if (File.Exists(filePath))
        {
            return File.ReadAllLines(filePath)
                .Select(line => line.Split(','))
                .Where(columns => columns.Length > 0)
                .Select(columns => int.TryParse(columns[0], out int id) ? id : 0)
                .Max();
        }
        return -1;
    }

    public ConfigrationTable ReadConfigrationById(string id)
    {
        string filePath = "Configration.csv";
        if (File.Exists(filePath))
        {
            foreach (var line in File.ReadLines(filePath))
            {
                string[] columns = line.Split(',');
                if (columns[0] == id)
                {
                    return new ConfigrationTable
                    {
                        Id = int.Parse(columns[0]),
                        Max = int.Parse(columns[1]),
                        Min = int.Parse(columns[2]),
                        H_out = columns[3].Split('|', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList(),
                        C_out = columns[4].Split('|', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList(),
                        kp = int.Parse(columns[5]),
                        ki = int.Parse(columns[6]),
                        kd = int.Parse(columns[7]),
                        kl = int.Parse(columns[8]),
                        name=columns[9],
                        i_neut = int.Parse(columns[10]),
                        i_mot1 = int.Parse(columns[11]),
                        i_mot2 = int.Parse(columns[12]),
                    };
                }
            }
        }
        return null;
    }

    public bool AddConfigration(ConfigrationTable data)
    {
        string filePath = "Configration.csv";
        if (File.Exists(filePath))
        {
            string newEntry = string.Join(",", [
                GetMaxId() + 1,
                data.Max,
                data.Min,
                string.Join("|", data.H_out),
                string.Join("|", data.C_out),
                data.kp,
                data.ki,
                data.kd,
                data.kl,
                data.name,
                data.i_neut,
                data.i_mot1,
                data.i_mot2
            ]);
            File.AppendAllText(filePath, newEntry + Environment.NewLine);
            return true;
        }
        return false;
    }

    public bool DeleteConfigration(string id)
    {
        string filePath = "Configration.csv";
        if (File.Exists(filePath))
        {
            var filteredLines = File.ReadLines(filePath).Where(line => !line.StartsWith(id + ",")).ToArray();
            File.WriteAllLines(filePath, filteredLines);
            return true;
        }
        return false;
    }

    public bool UpdateConfigration(ConfigrationTable updatedConfig)
    {
        string filePath = "Configration.csv";
        if (File.Exists(filePath))
        {
            string[] lines = File.ReadAllLines(filePath);
            bool configFound = false;

            for (int i = 1; i < lines.Length; i++)
            {
                string[] columns = lines[i].Split(',');

                if (columns.Length < 10)
                    continue;

                if (int.Parse(columns[0]) == updatedConfig.Id)
                {
                    if (updatedConfig.Max != default(int))
                        columns[1] = updatedConfig.Max.ToString();

                    if (updatedConfig.Min != default(int))
                        columns[2] = updatedConfig.Min.ToString();

                    if (updatedConfig.H_out.Count > 0)
                        columns[3] = string.Join("|", updatedConfig.H_out);

                    if (updatedConfig.C_out.Count > 0)
                        columns[4] = string.Join("|", updatedConfig.C_out);

                    if (updatedConfig.kp != default(int))
                        columns[5] = updatedConfig.kp.ToString();

                    if (updatedConfig.ki != default(int))
                        columns[6] = updatedConfig.ki.ToString();

                    if (updatedConfig.kd != default(int))
                        columns[7] = updatedConfig.kd.ToString();

                    if (updatedConfig.kl != default(int))
                        columns[8] = updatedConfig.kl.ToString();
                    if (!string.IsNullOrEmpty(updatedConfig.name))
                        columns[9] = updatedConfig.name;
                    if (updatedConfig.i_neut != default(int))
                        columns[10] = updatedConfig.i_neut.ToString();
                    if (updatedConfig.i_mot1 != default(int))
                        columns[11] = updatedConfig.i_mot1.ToString();
                    if (updatedConfig.i_mot2 != default(int))
                        columns[12] = updatedConfig.i_mot2.ToString();


                    lines[i] = string.Join(",", columns);
                    configFound = true;
                    break;
                }
            }

            if (configFound)
            {
                File.WriteAllLines(filePath, lines);
                return true;
            }
        }
        return false;
    }
}
