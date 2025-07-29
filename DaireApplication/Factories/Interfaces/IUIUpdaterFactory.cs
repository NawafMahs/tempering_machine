using Avalonia.Controls;
using DaireApplication.Services.Recipes;
using DaireApplication.ViewModels;
using System.Collections.Generic;

namespace DaireApplication.Factories.Interfaces;

public interface IUIUpdaterFactory
{
    IUIUpdater Create(TextBlock footerDate, TextBlock footerTime, TextBlock footerMsg, List<Error> errors);
}