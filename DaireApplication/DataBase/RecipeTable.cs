using DaireApplication;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaApplication1.DataBase
{
    public class RecipeTable
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public float TankTemp { get; set; } = 0;
        public float FountainTemp { get; set; } = 0;
        public bool? Mixer { get; set; } = false;
        public bool? Fountain { get; set; }=false;
        public bool? MoldHeater { get; set; }=false;
        public bool? Vibration { get; set; } = false;
        public bool? VibHeater { get; set; } = false;
        public bool? Pedal { get; set; } = false;
        public int PedalOnTime { get; set; } = 0;
        public int PedalOffTime { get; set; } = 0;
        public float HeatingGoal { get; set; } = 37;
        public float CoolingGoal { get; set; } = 25;
        public float PouringGoal { get; set; } = 30;

        public RecipeTable()
        {
            Mixer = null;
            Fountain=null;
            MoldHeater = null;
            Vibration = null;
            VibHeater = null;
            Pedal = null;
        }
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
                            TankTemp = float.Parse(columns[2]),
                            FountainTemp = float.Parse(columns[3]),
                            Mixer = columns[4] == "1",
                            Fountain = columns[5] == "1",
                            MoldHeater = columns[6]=="1",
                            Vibration = columns[7] == "1",
                            VibHeater = columns[8]== "1",
                            Pedal = columns[9]=="1",
                            PedalOnTime = int.Parse(columns[10]),
                            PedalOffTime = int.Parse(columns[11]),
                            HeatingGoal = float.Parse(columns[12]),
                            CoolingGoal = float.Parse(columns[13]),
                            PouringGoal = float.Parse(columns[14]),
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
        public bool DoesNameExist(string searchName)
        {
            string filePath = "Recipe.csv";

            if (!File.Exists(filePath))
                return false;

            string[] lines = File.ReadAllLines(filePath);

            return lines
                .Select(line => line.Split(','))
                .Where(columns => columns.Length > 1) // Make sure there is a second column
                .Any(columns => string.Equals(columns[1].Trim(), searchName, StringComparison.OrdinalIgnoreCase));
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

                        recipe.Id = int.Parse(columns[0]);
                        recipe.Name = columns[1];
                        recipe.TankTemp = float.Parse(columns[2]);
                        recipe.FountainTemp = float.Parse(columns[3]);
                        recipe.Mixer = columns[4] == "1";
                        recipe.Fountain = columns[5] == "1";
                        recipe.MoldHeater = columns[6] == "1";
                        recipe.Vibration = columns[7] == "1";
                        recipe.VibHeater = columns[8] == "1";
                        recipe.Pedal = columns[9] == "1";
                        recipe.PedalOnTime = int.Parse(columns[10]);
                        recipe.PedalOffTime = int.Parse(columns[11]);
                        recipe.HeatingGoal = float.Parse(columns[12]);
                        recipe.CoolingGoal = float.Parse(columns[13]);
                        recipe.PouringGoal = float.Parse(columns[14]);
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
                string newEntry = string.Join(",", [GetMaxId() +1, data.Name,data.TankTemp, data.FountainTemp, data.Mixer.Value?"1":"0", data.Fountain.Value ? "1" : "0", data.MoldHeater.Value ? "1" : "0", data.Vibration.Value ? "1" : "0", data.VibHeater.Value ? "1" : "0", data.Pedal.Value ? "1":"0",data.PedalOnTime,data.PedalOffTime, data.HeatingGoal,data.CoolingGoal,data.PouringGoal]);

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

        public bool UpdateRecipe(RecipeTable updatedRecipe)
        {
            string filePath = "Recipe.csv";

            if (File.Exists(filePath))
            {
                string[] lines = File.ReadAllLines(filePath);
                bool recipeFound = false;

                // Assume the first line is a header; data starts from index 1
                for (int i = 1; i < lines.Length; i++)
                {
                    string[] columns = lines[i].Split(',');

                    // Ensure the line has the expected number of columns (15 in this case)
                    if (columns.Length < 15)
                        continue;

                    // Find the recipe by ID (assuming ID is in the first column)
                    if (int.Parse(columns[0]) == updatedRecipe.Id)
                    {
                        // Update Name if a new non-empty value is provided
                        if (!string.IsNullOrWhiteSpace(updatedRecipe.Name))
                        {
                            columns[1] = updatedRecipe.Name;
                        }
                        // Update TankTemp if not default (0)
                        if (updatedRecipe.TankTemp != default(float))
                        {
                            columns[2] = updatedRecipe.TankTemp.ToString(System.Globalization.CultureInfo.InvariantCulture);
                        }
                        // Update FountainTemp if not default
                        if (updatedRecipe.FountainTemp != default(float))
                        {
                            columns[3] = updatedRecipe.FountainTemp.ToString(System.Globalization.CultureInfo.InvariantCulture);
                        }
                        // Update Mixer (bool): only update if value is not default and is true
                        if (updatedRecipe.Mixer != null)
                        {
                            columns[4] = updatedRecipe.Mixer.Value?"1":"0";
                        }
                        // Update Fountain (bool)
                        if (updatedRecipe.Fountain != null)
                        {
                            columns[5] = updatedRecipe.Fountain.Value? "1":"0";
                        }
                        // Update MoldHeater (bool)
                        if (updatedRecipe.MoldHeater != null)
                        {
                            columns[6] = updatedRecipe.MoldHeater.Value? "1":"0";
                        }
                        // Update Vibration (bool)
                        if (updatedRecipe.Vibration != null)
                        {
                            columns[7] = updatedRecipe.Vibration.Value? "1":"0";
                        }
                        // Update VibHeater (bool)
                        if (updatedRecipe.VibHeater != null)
                        {
                            columns[8] = updatedRecipe.VibHeater.Value?"1":"0";
                        }
                        // Update Pedal (bool)
                        if (updatedRecipe.Pedal != null)
                        {
                            columns[9] = updatedRecipe.Pedal.Value?"1":"0";
                        }
                        // Update PedalOnTime (int)
                        if (updatedRecipe.PedalOnTime != default(int))
                        {
                            columns[10] = updatedRecipe.PedalOnTime.ToString();
                        }
                        // Update PedalOffTime (int)
                        if (updatedRecipe.PedalOffTime != default(int))
                        {
                            columns[11] = updatedRecipe.PedalOffTime.ToString();
                        }
                        // Update HeatingGoal (float)
                        if (updatedRecipe.HeatingGoal != default(float))
                        {
                            columns[12] = updatedRecipe.HeatingGoal.ToString(System.Globalization.CultureInfo.InvariantCulture);
                        }
                        // Update CoolingGoal (float)
                        if (updatedRecipe.CoolingGoal != default(float))
                        {
                            columns[13] = updatedRecipe.CoolingGoal.ToString(System.Globalization.CultureInfo.InvariantCulture);
                        }
                        // Update PouringGoal (float)
                        if (updatedRecipe.PouringGoal != default(float))
                        {
                            columns[14] = updatedRecipe.PouringGoal.ToString(System.Globalization.CultureInfo.InvariantCulture);
                        }

                        // Reassemble the updated CSV line
                        lines[i] = string.Join(",", columns);
                        recipeFound = true;
                        break; // Since IDs are unique, exit the loop after updating
                    }
                }

                if (recipeFound)
                {
                    File.WriteAllLines(filePath, lines);
                    return true;
                }
                else
                {
                    return false; // Recipe with the matching ID was not found
                }
            }
            else
            {
                return false; // File does not exist
            }
        }

    }
}
