using Avalonia.Controls;
using Avalonia.Interactivity;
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
    public class ScreenLoop
    {
        public static async void Screen(MainWindow _mainWindow)
        {
            //var screenData = _screeen.ReadScreens()?[0];
            //SetBrightness((int)(screenData.brightness/100*255));

            while (true)
            {
                // screenData = _screeen.ReadScreens()?[0];

                //if ((DateTime.Now - lastActivity).TotalSeconds >= screenData?.dimSec)
                //{
                //    SetBrightness(51); // 20% of 255
                //}
                //if ((DateTime.Now - lastActivity).TotalSeconds >= screenData?.offSec)
                //{
                //    SetBrightness(0);
                //}


                foreach (var item in _mainWindow.errors.ToList())
                {

                    if ((DateTime.Now - item.errorDate).TotalSeconds >= 1)
                    {
                        if (!item.isShowen)
                        {
                            Dispatcher.UIThread.Post(() =>
                            {
                                _mainWindow.errorMsg.Text += $"\n- {item.GetDisplayNames(item.Condition)}";
                                item.isShowen = true;
                            });
                        }
                        if (item.isDeleted)
                        {
                            Dispatcher.UIThread.Post(() =>
                            {
                                _mainWindow.errorMsg.Text = _mainWindow.errorMsg.Text.Replace($"- {item.GetDisplayNames(item.Condition)}", "");
                                _mainWindow.errors.Remove(item);
                            });
                        }
                        Dispatcher.UIThread.Post(() =>
                        {
                            _mainWindow.errorMsg.Text = _mainWindow.errorMsg.Text.Trim();
                        });

                    }
                }

                if (_mainWindow.errors.Count > 0 && (DateTime.Now - _mainWindow.errors.Min(x => x.errorDate)).TotalSeconds >= 1)
                {
                    await Dispatcher.UIThread.InvokeAsync(() =>
                    {
                        _mainWindow.errorLogo.IsVisible = true;

                        _mainWindow.errorLogo.Tag = $"Error Numbers: {_mainWindow.errors.Count}";
                        _mainWindow.footerMsg.Text = $"Error Numbers: {_mainWindow.errors.Count}";
                        _mainWindow.errorLogoBtn.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    });

                }
                else
                {
                    Dispatcher.UIThread.Post(() =>
                    {
                        _mainWindow.errors.Clear();
                        _mainWindow.errorLogo.IsVisible = false;
                        _mainWindow.errorPopupOverlay.IsVisible = false;
                    });
                }
                Thread.Sleep(1000);
            }
        }

    }
}
