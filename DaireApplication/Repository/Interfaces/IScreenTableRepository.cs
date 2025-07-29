using DaireApplication.DataBase;
using System.Collections.Generic;

namespace DaireApplication.Repository.Interfaces;

public interface IScreenTableRepository
{
    List<ScreenTable> ReadScreens();
    bool UpdateScreen(ScreenTable updatedScreen);
}