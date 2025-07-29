using DaireApplication.DataBase;
using DaireApplication.Repository.Interfaces;
using DaireApplication.Services.Config.Interfaces;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace DaireApplication.Services.Config.Implementations;

internal class MappingReaderService(IScreenTableRepository screenTableRepository) : IMappingReaderService
{
    private readonly string filePath = DataPathManager.GetDataFilePath("Mapping.csv");
    public List<Mapping> Mappings { get; set; } = [];
    public List<Mapping> ReadMappings()
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException($"Mapping file not found: {filePath}");


        using var reader = new StreamReader(filePath);
        string header = reader.ReadLine();
        while (!reader.EndOfStream)
        {
            string[] columns = reader.ReadLine().Split(',');
            Mappings.Add(new Mapping
            {
                Id = int.Parse(columns[0]),
                Name = columns[1],
                Address = columns[2],
                IsRead = columns[3] == "1" || columns[3] == "True",
                BitNumbers = columns[4] != "" ? columns[4].Split('|').Select(int.Parse).ToList() : new List<int>()
            });
        }

        return Mappings;
    }

    private Mapping? ParseMappingLine(string? line)
    {
        if (string.IsNullOrWhiteSpace(line)) return null;

        var columns = line.Split(',');
        if (columns.Length < 5) return null;

        try
        {
            return new Mapping
            {
                Id = int.Parse(columns[0]),
                Name = columns[1],
                Address = columns[2],
                IsRead = columns[3].Equals("1", StringComparison.OrdinalIgnoreCase) ||
                         columns[3].Equals("True", StringComparison.OrdinalIgnoreCase),
                BitNumbers = string.IsNullOrWhiteSpace(columns[4])
                    ? new List<int>()
                    : columns[4].Split('|').Select(int.Parse).ToList()
            };
        }
        catch
        {
            return null;
        }
    }

    public Mapping? ReadMappingById(string id)
    {
        if (!File.Exists(filePath)) return null;

        foreach (var line in File.ReadLines(filePath))
        {
            var columns = line.Split(',');
            if (columns[0] == id)
            {
                return new Mapping
                {
                    Id = int.Parse(columns[0]),
                    Name = columns[1],
                    Address = columns[2],
                    IsRead = columns[3] == "1",
                    BitNumbers = columns[4].Split('|').Select(int.Parse).ToList()
                };
            }
        }

        return null;
    }

    public int GetMaxId()
    {
        if (!File.Exists(filePath)) return -1;

        return File.ReadLines(filePath)
                   .Skip(1)
                   .Select(line => line.Split(','))
                   .Where(cols => cols.Length > 0)
                   .Select(cols => int.TryParse(cols[0], out var id) ? id : 0)
                   .DefaultIfEmpty(0)
                   .Max();
    }

    public bool AddMapping(Mapping data)
    {
        if (!File.Exists(filePath)) return false;

        var newEntry = string.Join(",", new[]
        {
            (GetMaxId() + 1).ToString(),
            data.Name,
            data.Address,
            data.IsRead ? "1" : "0",
            string.Join("|", data.BitNumbers)
        });

        File.AppendAllText(filePath, newEntry + Environment.NewLine);
        return true;
    }

    public bool DeleteMapping(string id)
    {
        if (!File.Exists(filePath)) return false;

        var filteredLines = File.ReadLines(filePath)
            .Where(line => !line.StartsWith(id + ","))
            .ToList();

        File.WriteAllLines(filePath, filteredLines);
        return true;
    }

    public bool UpdateMapping(Mapping updatedMapping)
    {
        if (!File.Exists(filePath)) return false;

        var lines = File.ReadAllLines(filePath);
        bool found = false;

        for (int i = 1; i < lines.Length; i++)
        {
            var columns = lines[i].Split(',');

            if (columns.Length < 5)
                continue;

            if (int.Parse(columns[0]) == updatedMapping.Id)
            {
                if (!string.IsNullOrWhiteSpace(updatedMapping.Name))
                    columns[1] = updatedMapping.Name;

                if (!string.IsNullOrWhiteSpace(updatedMapping.Address))
                    columns[2] = updatedMapping.Address;

                columns[3] = updatedMapping.IsRead ? "1" : "0";

                if (updatedMapping.BitNumbers.Any())
                    columns[4] = string.Join("|", updatedMapping.BitNumbers);

                lines[i] = string.Join(",", columns);
                found = true;
                break;
            }
        }

        if (found)
        {
            File.WriteAllLines(filePath, lines);
            return true;
        }

        return false;
    }

    public bool DeleteBitNumber(int id, int bitNumber)
    {
        if (!File.Exists(filePath)) return false;

        Mappings = ReadMappings();
        var record = Mappings.FirstOrDefault(x => x.Id == id);
        if (record != null && record.BitNumbers.Remove(bitNumber))
        {
            string header = File.ReadLines(filePath).FirstOrDefault() ?? "";

            using var writer = new StreamWriter(filePath);
            writer.WriteLine(header);

            foreach (var rec in Mappings)
            {
                string bitStr = string.Join("|", rec.BitNumbers);
                writer.WriteLine($"{rec.Id},{rec.Name},{rec.Address},{rec.IsRead},{bitStr}");
            }

            return true;
        }

        return false;
    }
}