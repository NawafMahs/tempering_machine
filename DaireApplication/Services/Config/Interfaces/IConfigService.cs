using DaireApplication.DataBase;
using System.Collections.Generic;

namespace DaireApplication.Services.Config.Interfaces;

public interface IConfigService
{
    List<ConfigrationTable> ReadConfigurations();
}
