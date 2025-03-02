using DaireApplication;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaApplication1.DataBase
{
    public class RecipeTable
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int TankTemp { get; set; } = 0;
        public bool Mixer { get; set; } = false;
        public float Pedal { get; set; } = 0;
        public int FountainTemp { get; set; } = 0;
        public bool Fountain { get; set; }=false;
        public bool Vibration { get; set; } = false;
        public bool Heater { get; set; } = false;


        public List<RecipeTable> ReadRecipes()
        {
            string filePath = "Recipe.csv";
            List<RecipeTable> recipes = new List<RecipeTable>();

            if (File.Exists(filePath))
            {
                using (StreamReader reader = new StreamReader(filePath))
                {
                    // Skip header
                    string header = reader.ReadLine();
                    while (!reader.EndOfStream)
                    {
                        string line = reader.ReadLine();
                        string[] columns = line.Split(',');
                        recipes.Add(new RecipeTable
                        {
                            Id = int.Parse(columns[0]),
                            Name = columns[1],
                            TankTemp = int.Parse(columns[2]),
                            Mixer = columns[3] == "1",
                            Pedal = float.Parse(columns[4]),
                            FountainTemp = int.Parse(columns[5]),
                            Fountain = columns[6] == "1",
                            Vibration = columns[7] == "1",
                            Heater = columns[8] == "1"
                        });
                    }
                }
                return recipes;

            }
            else
            {
                return null;
            }
        } 
        public int GetMaxId()
        {
            string filePath = "Recipe.csv";

            if (File.Exists(filePath))
            {
                string[] lines = File.ReadAllLines(filePath);

                // Get the maximum ID
                int maxId = lines
                    .Select(line => line.Split(',')) // Split each line into columns
                    .Where(columns => columns.Length > 0) // Ensure non-empty lines
                    .Select(columns => int.TryParse(columns[0], out int id) ? id : 0) // Convert ID column to integer
                    .Max(); // Get the maximum value
                return maxId;
            }
            else
            {
                return -1;
            }
        }
        public RecipeTable ReadRecipesById(string id)
        {
            string filePath = "Recipe.csv";
            RecipeTable recipe = new RecipeTable();

            if (File.Exists(filePath))
            {
                string[] lines = File.ReadAllLines(filePath);

                foreach (string line in lines)
                {
                    string[] columns = line.Split(',');

                    if (columns[0] == id) // Comparing name
                    {
                        recipe.Id= int.Parse(columns[0]);
                        recipe.Name= columns[1];
                        recipe.TankTemp = int.Parse(columns[2]);
                        recipe.Mixer= columns[3] == "1" ? true : false;
                        recipe.Pedal= float.Parse(columns[4]);
                        recipe.FountainTemp = int.Parse(columns[5]);
                        recipe.Fountain = columns[6] == "1" ? true : false;
                        recipe.Vibration= columns[7] == "1" ? true : false;
                        recipe.Heater= columns[8] == "1" ? true : false;
                        return recipe ;
                    }
                }
                return null;


            }
            else
            {
                return null;
            }
        } 
        public bool AddRecipe(RecipeTable data)
        {
            string filePath = "Recipe.csv";

            if (File.Exists(filePath))
            {

                // New data to append
                string newEntry = string.Join(",", [GetMaxId() +1, data.Name,data.TankTemp,data.Mixer?"1":"0",data.Pedal,data.FountainTemp,data.Fountain ? "1" : "0", data.Vibration ? "1" : "0", data.Heater ? "1" : "0"]);

                // Appending the new entry to the file
                File.AppendAllText(filePath, newEntry + Environment.NewLine);
                return true;
            }
            else
            {
                return false;
            }
       





        }
        public bool DeleteRecipe(string id)
        {
            string filePath = "Recipe.csv";

            if (File.Exists(filePath))
            {
                string[] lines = File.ReadAllLines(filePath);
                var filteredLines = lines.Where(line => !line.StartsWith(id + ",")).ToArray(); // Exclude target ID

                File.WriteAllLines(filePath, filteredLines); // Write updated file
                return true;
            }
            else
            {
                return false;
            }



        }
    }
}
