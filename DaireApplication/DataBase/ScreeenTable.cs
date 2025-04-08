using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DaireApplication.DataBase
{
    public class ScreeenTable
    {
        public int Id { get; set; }
        public int brightness { get; set; }
        public float dimSec { get; set; }
        public float offSec { get; set; }


        public List<ScreeenTable>? ReadScreens()
        {
            string FilePath = "Screen.csv";

            if (!File.Exists(FilePath))
                return null;

            string[] lines = File.ReadAllLines(FilePath);
            List<ScreeenTable> screens = new();

            for (int i = 1; i < lines.Length; i++)
            {
                string[] columns = lines[i].Split(',');

                screens.Add(new ScreeenTable
                {
                    Id = int.Parse(columns[0]),
                    brightness = int.Parse(columns[1]),
                    dimSec = int.Parse(columns[2]),
                    offSec = int.Parse(columns[3])
                });
            }

            return screens;
        }

        public bool UpdateScreen(ScreeenTable updatedScreen)
        {
            string FilePath = "Screen.csv";

            if (!File.Exists(FilePath))
                return false;

            string[] lines = File.ReadAllLines(FilePath);
            bool updated = false;

            for (int i = 1; i < lines.Length; i++)
            {
                string[] columns = lines[i].Split(',');

                if (int.Parse(columns[0]) == updatedScreen.Id)
                {
                    columns[1] = updatedScreen.brightness.ToString();
                    columns[2] = updatedScreen.dimSec.ToString();
                    columns[3] = updatedScreen.offSec.ToString();

                    lines[i] = string.Join(",", columns);
                    updated = true;
                }
            }

            if (updated)
            {
                File.WriteAllLines(FilePath, lines);
                return true;
            }

            return false;
        }
    }

}
