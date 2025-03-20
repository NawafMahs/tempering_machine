using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DaireApplication.DataBase
{
    public class HVOTable
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<int> bitNumbers { get; set; }
        public ushort RegisterAddress{ get; set; }

        public HVOTable()
        {
                
        }


        // Function 1: Read all HVO records from HVO.csv
        public List<HVOTable> ReadHVORecords()
        {
            string filePath = "HVO.csv";
            List<HVOTable> hvoList = new List<HVOTable>();

            if (File.Exists(filePath))
            {
                using (StreamReader reader = new StreamReader(filePath))
                {
                    // Skip header
                    string header = reader.ReadLine();
                    while (!reader.EndOfStream)
                    {
                        string line = reader.ReadLine();
                        if (string.IsNullOrWhiteSpace(line))
                            continue;
                        string[] columns = line.Split(',');
                        hvoList.Add(new HVOTable
                        {
                            Id = int.Parse(columns[0]),
                            Name = columns[1],
                            // Assuming bitNumbers are stored as semicolon-separated values
                            bitNumbers = columns[2]
                                          .Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries)
                                          .Select(num => int.Parse(num))
                                          .ToList(),
                            RegisterAddress = ushort.Parse(columns[3])
                        });
                    }
                }
                return hvoList;
            }
            else
            {
                return null;
            }
        }

        // Function 2: Update a record by name in the CSV file
        public bool UpdateHVOByName(string name, HVOTable updatedHVO)
        {
            string filePath = "HVO.csv";
            if (!File.Exists(filePath))
                return false;

            // Read all records (excluding header)
            List<HVOTable> hvoList = ReadHVORecords();
            bool found = false;

            // Update the matching record
            for (int i = 0; i < hvoList.Count; i++)
            {
                if (hvoList[i].Name.Equals(name, StringComparison.OrdinalIgnoreCase))
                {
                    hvoList[i].Id = updatedHVO.Id;
                    hvoList[i].Name = updatedHVO.Name;
                    hvoList[i].bitNumbers = updatedHVO.bitNumbers;
                    hvoList[i].RegisterAddress = updatedHVO.RegisterAddress;
                    found = true;
                    break;
                }
            }

            if (found)
            {
                // Read the header from the original file
                string header;
                using (StreamReader sr = new StreamReader(filePath))
                {
                    header = sr.ReadLine();
                }

                // Write the header back, then the updated records
                using (StreamWriter writer = new StreamWriter(filePath))
                {
                    writer.WriteLine(header);
                    foreach (var hvo in hvoList)
                    {
                        string bitNumbersStr = string.Join(";", hvo.bitNumbers);
                        writer.WriteLine($"{hvo.Id},{hvo.Name},{bitNumbersStr},{hvo.RegisterAddress}");
                    }
                }
            }
            return found;
        }

        // Function 3: Read a single HVO record by name
        public HVOTable ReadHVOByName(string name)
        {
            string filePath = "HVO.csv";
            if (!File.Exists(filePath))
                return null;

            List<HVOTable> hvoList = ReadHVORecords();
            // Returns the first record matching the name (ignoring case) or null if not found
            return hvoList.FirstOrDefault(h => h.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        }

        public bool DeleteBitNumberFromHVO(int bitNumber)
        {
            string filePath = "HVO.csv";
            if (!File.Exists(filePath))
                return false;

            List<HVOTable> hvoList = ReadHVORecords();
            // Find the first record whose bitNumbers contains the specified bit number.
            HVOTable record = hvoList.FirstOrDefault(h => h.bitNumbers != null && h.bitNumbers.Contains(bitNumber));

            if (record != null)
            {
                // Remove the bit number from the record's list.
                record.bitNumbers.Remove(bitNumber);

                // Read the header from the original file.
                string header;
                using (StreamReader sr = new StreamReader(filePath))
                {
                    header = sr.ReadLine();
                }

                // Write the header and all updated records back to the file.
                using (StreamWriter writer = new StreamWriter(filePath))
                {
                    writer.WriteLine(header);
                    foreach (var hvo in hvoList)
                    {
                        string bitNumbersStr = hvo.bitNumbers != null ? string.Join(";", hvo.bitNumbers) : "";
                        writer.WriteLine($"{hvo.Id},{hvo.Name},{bitNumbersStr},{hvo.RegisterAddress}");
                    }
                }
                return true;
            }
            return false;
        }


    }
}
