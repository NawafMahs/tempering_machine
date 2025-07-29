namespace DaireApplication.ViewModels.StateContainers;

public class RecipeState
{
    public int Heating { get; set; } = -1;
    public int Cooling { get; set; } = -1;
    public int Pouring { get; set; } = -1;

    public int HeatingSeconds { get; set; }
    public int CoolingSeconds { get; set; }
    public int PouringSeconds { get; set; }

    public bool IsHeatingTimerStarted { get; set; }
    public bool IsCoolingTimerStarted { get; set; }
    public bool IsPouringTimerStarted { get; set; }
}