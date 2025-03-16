using AvaloniaApplication1.DataBase;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DaireApplication.DataBase
{
    public class MachineTable
    {

        public int Id { get; set; }
        public float TankMaxHeat { get; set; } = 0;
        public float PumbMaxHeat { get; set; } = 0;
        public int PumbDelay { get; set; } = 0;
        public int MixerDelay { get; set; } = 0;
        public int HeatingDelay { get; set; } = 0;
        public int CoolingDelay { get; set; } = 0;
        public int PouringDelay { get; set; } = 0;



        public MachineTable ReadMachine()
        {
            string filePath = "Machine.csv";
            MachineTable machine = new MachineTable();

            if (File.Exists(filePath))
            {
                string[] lines = File.ReadAllLines(filePath);

                foreach (string line in lines)
                {
                    string[] columns = line.Split(',');

                    if (columns[0] == "1") // Comparing name
                    {

                        machine.Id = int.Parse(columns[0]);
                        machine.TankMaxHeat =float.Parse(columns[1]);
                        machine.PumbMaxHeat = float.Parse(columns[2]);
                        machine.PumbDelay = int.Parse(columns[3]);
                        machine.MixerDelay = int.Parse(columns[4]);
                        machine.HeatingDelay = int.Parse(columns[5]);
                        machine.CoolingDelay = int.Parse(columns[6]);
                        machine.PouringDelay = int.Parse(columns[7]);
                        return machine;
                    }
                }
                return null;


            }
            else
            {
                return null;
            }
        }
    }
}
