using Avalonia.Controls;
using DaireApplication.Factories.Interfaces;
using DaireApplication.Services.Recipes;
using DaireApplication.Services.Serial.Implementations;
using DaireApplication.ViewModels;
using System.Collections.Generic;

namespace DaireApplication.Factories;

internal class UIUpdaterFactory : IUIUpdaterFactory
{
    public IUIUpdater Create(TextBlock footerDate, TextBlock footerTime, TextBlock footerMsg, List<Error> errors)
    {
        return new UIUpdater(footerDate, footerTime, footerMsg, errors);
    }
}
