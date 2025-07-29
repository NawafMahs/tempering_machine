using DaireApplication.Setting;

namespace DaireApplication.Services.Errors;

public class ErrorSettingsProvider : IErrorSettingsProvider
{
    public ErrorSettings GetErrorSettings()
    {
        // For now, just return hardcoded values
        return new ErrorSettings
        {
            GridFreq = 500,
            PhaseNumber = 3
        };
    }
}
