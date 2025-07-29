using DaireApplication.ViewModels;
using System.Collections.Generic;

namespace DaireApplication.Services.Grid;

public interface IGridErrorCheckerService
{
    void CheckErrors(List<int> inputValues, List<bool> brdFlags, List<Error> errors);  
}
