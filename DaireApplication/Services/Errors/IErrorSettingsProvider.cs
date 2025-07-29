using DaireApplication.Setting;

namespace DaireApplication.Services.Errors;

public interface IErrorSettingsProvider
{
    ErrorSettings GetErrorSettings();
}
