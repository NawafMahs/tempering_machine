using DaireApplication.DataBase;
using DaireApplication.Repository.Interfaces;
using System.Collections.Generic;

namespace DaireApplication.Repository;

public class ScreenTableRepository(ScreenTable screenTable) : IScreenTableRepository
{
    private readonly ScreenTable _screenTable = screenTable;

    public List<ScreenTable> ReadScreens() => _screenTable.ReadScreens() ?? [];
    public bool UpdateScreen(ScreenTable updatedScreen) => _screenTable.UpdateScreen(updatedScreen);
}