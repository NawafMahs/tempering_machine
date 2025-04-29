using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;
using DaireApplication.ViewModels;
using DaireApplication.Views;
using System;
using System.Collections.Generic;
using System.Diagnostics;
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


                foreach (var item in MainWindow.errors.ToList())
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
                                MainWindow.errors.Remove(item);
                            });
                        }
                        Dispatcher.UIThread.Post(() =>
                        {
                            _mainWindow.errorMsg.Text = _mainWindow.errorMsg.Text.Trim();
                            if (_mainWindow.ContentArea.Content is Settings settings)
                            {
                                settings.mixerBtn.IsEnabled = false;
                                settings.fountainBtn.IsEnabled = false;
                                settings.moldHeaterBtn.IsEnabled = false;
                                settings.vibrationBtn.IsEnabled = false;
                                settings.vibHeaterBtn.IsEnabled = false;
                                _mainWindow.PreHeatingBtn.IsEnabled = false;
                                _mainWindow.recipeStartBtn.IsEnabled = false;
                            }
                        });

                    }
                }

                if (MainWindow.errors.Count > 0 && (DateTime.Now - MainWindow.errors.Min(x => x.errorDate)).TotalSeconds >= 1)
                {
                     Dispatcher.UIThread.Post(() =>
                    {
                        _mainWindow.errorLogo.IsVisible = true;

                        _mainWindow.errorLogo.Tag = $"Error Numbers: {MainWindow.errors.Count}";
                        _mainWindow.footerMsg.Text = $"Error Numbers: {MainWindow.errors.Count}";
                        //_mainWindow.errorLogoBtn.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    });

                }
                else
                {
                   Dispatcher.UIThread.Post(() =>
                    {
                        //MainWindow.errors.Clear();
                        _mainWindow.errorLogo.IsVisible = false;
                        _mainWindow.errorPopupOverlay.IsVisible = false;
                        if (_mainWindow.ContentArea.Content is Settings settings)
                        {
                            settings.mixerBtn.IsEnabled = true;
                            settings.fountainBtn.IsEnabled = true;
                            settings.moldHeaterBtn.IsEnabled = true;
                            settings.vibrationBtn.IsEnabled = true;
                            settings.vibHeaterBtn.IsEnabled = true;
                            _mainWindow.PreHeatingBtn.IsEnabled = true;
                            _mainWindow.recipeStartBtn.IsEnabled = true;
                        }
                    });
                }
                await Task.Delay(1000);
            }
        }

    }
}
