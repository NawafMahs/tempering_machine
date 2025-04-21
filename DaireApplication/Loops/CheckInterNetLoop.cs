using Avalonia.Threading;
using DaireApplication.ViewModels;
using DaireApplication.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace DaireApplication.Loops
{
    public class CheckInterNetLoop
    {
        public static async void CheckInterNet(MainWindow _mainWindow)
        {

            while (true)
            {
                if (!Error.IsInternetAvailable())
                {
                    Dispatcher.UIThread.Post(() =>
                    {
                        _mainWindow.warningLogo.IsVisible = true;
                        _mainWindow.warningMsg.Text = "No Internet Access";
                    });

                }
                else
                {
                    Dispatcher.UIThread.Post(() =>
                    {
                        _mainWindow.warningLogo.IsVisible = false;
                        _mainWindow.warningMsg.Text = "";
                    });

                }
                Thread.Sleep(1000);
            }
        }

    }
}
