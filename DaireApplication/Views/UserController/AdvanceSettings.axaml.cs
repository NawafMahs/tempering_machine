using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.LogicalTree;
using Avalonia.Markup.Xaml;
using DaireApplication.DataBase;
using DaireApplication.Views;
using DynamicData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using static DaireApplication.Views.MainWindow;

namespace DaireApplication;

public partial class AdvanceSettings : UserControl
{
    public HVOTable _hvoTable ;
    public List<HVOTable> _allHVORecordes;
    public Mapping _mapping;
    public ConfigrationTable _configration;
    public List<Mapping> _mappingRecordes;
    MainWindow _mainWindow;
    public AdvanceSettings(MainWindow mainWindow)
    {
        InitializeComponent();
        _mainWindow = mainWindow;
        _hvoTable = new HVOTable();
        _allHVORecordes = _hvoTable.ReadHVORecords();
        _mapping = new Mapping();
        _mappingRecordes = _mapping.ReadMappings();
        _configration = new();

        setDefaultValues();
        kp.AddHandler(TextInputEvent, OnTextInput, RoutingStrategies.Tunnel);
        ki.AddHandler(TextInputEvent, OnTextInput, RoutingStrategies.Tunnel);
        kd.AddHandler(TextInputEvent, OnTextInput, RoutingStrategies.Tunnel);
        kl.AddHandler(TextInputEvent, OnTextInput, RoutingStrategies.Tunnel);

    }
    public AdvanceSettings()
    {
        InitializeComponent();
    }
    private void HVOChanged(object? sender, RoutedEventArgs e)
    {
        if (sender is ComboBox comboBox)
        {
            if (comboBox.SelectedItem is ComboBoxItem selectedItem)
            {
                // Get the displayed content

                //HVO
               var result= _mappingRecordes.FindAll(x => x.Address == "40002").Find(c=>c.Name==selectedItem.Content.ToString());
                if (result!=null)
                {
                    if (!result.BitNumbers.Contains(int.Parse(comboBox.Tag.ToString())))
                    {
                        var oldRecord = _mappingRecordes.Find(x => x.Address == "40002" && x.BitNumbers.Contains(int.Parse(comboBox.Tag.ToString())));
                        if (oldRecord!=null)
                        {
                            _mapping.DeleteBitNumber(oldRecord.Id, int.Parse(comboBox.Tag.ToString()));

                        }
                        result.BitNumbers.Add(int.Parse(comboBox.Tag.ToString()));
                        _mapping.UpdateMapping(result);
                        setDefaultValues();
                    }

                }
                else
                {
                    var oldRecord = _mappingRecordes.Find(x => x.Address == "40002" && x.BitNumbers.Contains(int.Parse(comboBox.Tag.ToString())));
                    if (oldRecord != null)
                    {
                        _mapping.DeleteBitNumber(oldRecord.Id, int.Parse(comboBox.Tag.ToString()));

                    }
                }


                _mappingRecordes = _mapping.ReadMappings();
                _mainWindow._mapping = _mappingRecordes;
                var configrations = _configration.ReadConfigrations();
                List<int> H_outs = new();
                List<int> C_outs = new();
                var compressor = _mappingRecordes.Find(x => x.Name == "Compressor");
                if (compressor != null)
                {
                    if (compressor.BitNumbers.Count > 0)
                    {
                        configrations[2].C_out = compressor.BitNumbers;
                        C_outs.Add(compressor.BitNumbers);
                    }
                    else
                    {
                        configrations[2].C_out = [-1];
                    }


                }
                foreach (var item in configrations)
                {
                    var namedMap = _mappingRecordes.Find(x => x.Name == item.name);
                    if (namedMap!=null)
                    {
                        if (namedMap.BitNumbers.Count>0)
                        {
                            item.H_out = namedMap.BitNumbers;
                            H_outs.Add(namedMap.BitNumbers);
                            item.C_out = [-1];
                            _configration.UpdateConfigration(item);
                        }
                        else
                        {
                            item.H_out =[-1];
                            item.C_out = [-1];
                            _configration.UpdateConfigration(item);
                        }


                    }
                    else
                    {
                        item.H_out = H_outs;
                        item.C_out= C_outs;
                        _configration.UpdateConfigration(item);
                    }
                }

                _mainWindow.sendConfig = true;
            }

        }
    }

    private void TChanged(object? sender, RoutedEventArgs e)
    {
        if (sender is ComboBox comboBox)
        {
            if (comboBox.SelectedItem is ComboBoxItem selectedItem)
            {
                // Get the displayed content

                //HVO
                var result = _mappingRecordes.Find(c => c.Name.ToLower() == selectedItem.Tag.ToString().ToLower());
                if (result != null)
                {
                    if (!result.BitNumbers.Contains(int.Parse(comboBox.Tag.ToString())))
                    {
                        var oldRecord = _mappingRecordes.Find(x => x.Name.EndsWith("Temp") && x.BitNumbers.Contains(int.Parse(comboBox.Tag.ToString())));
                        if (oldRecord != null)
                        {
                            _mapping.DeleteBitNumber(oldRecord.Id, int.Parse(comboBox.Tag.ToString()));

                        }
                        result.BitNumbers.Add(int.Parse(comboBox.Tag.ToString()));
                        _mapping.UpdateMapping(result);
                        setDefaultValues();
                    }

                }
                else
                {
                    var oldRecord = _mappingRecordes.Find(x => x.Name.EndsWith("Temp") && x.BitNumbers.Contains(int.Parse(comboBox.Tag.ToString())));
                    if (oldRecord != null)
                    {
                        _mapping.DeleteBitNumber(oldRecord.Id, int.Parse(comboBox.Tag.ToString()));
                        setDefaultValues();


                    }
                }


                _mappingRecordes = _mapping.ReadMappings();
                _mainWindow._mapping = _mappingRecordes;

            }

        }
    }  
    private void LOVChanged(object? sender, RoutedEventArgs e)
    {
        if (sender is ComboBox comboBox)
        {
            if (comboBox.SelectedItem is ComboBoxItem selectedItem)
            {
                var result = _mappingRecordes.FindAll(x => x.Address == "40003").Find(c => c.Name.ToLower() == selectedItem.Tag.ToString().ToLower());
                if (result != null)
                {
                    if (!result.BitNumbers.Contains(int.Parse(comboBox.Tag.ToString())))
                    {
                        var oldRecord = _mappingRecordes.Find(x => x.Address == "40003" && x.BitNumbers.Contains(int.Parse(comboBox.Tag.ToString())));
                        if (oldRecord != null)
                        {
                            _mapping.DeleteBitNumber(oldRecord.Id, int.Parse(comboBox.Tag.ToString()));

                        }
                        result.BitNumbers.Add(int.Parse(comboBox.Tag.ToString()));
                        _mapping.UpdateMapping(result);
                        setDefaultValues();
                    }

                }
                else
                {
                    var oldRecord = _mappingRecordes.Find(x => x.Address == "40003" && x.BitNumbers.Contains(int.Parse(comboBox.Tag.ToString())));
                    if (oldRecord != null)
                    {
                        _mapping.DeleteBitNumber(oldRecord.Id, int.Parse(comboBox.Tag.ToString()));
                        setDefaultValues();


                    }
                }


                _mappingRecordes = _mapping.ReadMappings();
                _mainWindow._mapping = _mappingRecordes;

            }

        }
    } 
    private void InChanged(object? sender, RoutedEventArgs e)
    {
        if (sender is ComboBox comboBox)
        {
            if (comboBox.SelectedItem is ComboBoxItem selectedItem)
            {
                // Get the displayed content

                //HVO
                var result = _mappingRecordes.FindAll(x => x.Address == "30002").Find(c => c.Name.ToLower() == selectedItem.Content.ToString().ToLower());
                if (result != null)
                {
                    if (!result.BitNumbers.Contains(int.Parse(comboBox.Tag.ToString())))
                    {
                        var oldRecord = _mappingRecordes.Find(x => x.Address == "30002" && x.BitNumbers.Contains(int.Parse(comboBox.Tag.ToString())));
                        if (oldRecord != null)
                        {
                            _mapping.DeleteBitNumber(oldRecord.Id, int.Parse(comboBox.Tag.ToString()));

                        }
                        result.BitNumbers.Add(int.Parse(comboBox.Tag.ToString()));
                        _mapping.UpdateMapping(result);
                        setDefaultValues();
                    }

                }
                else
                {
                    var oldRecord = _mappingRecordes.Find(x => x.Address == "30002" && x.BitNumbers.Contains(int.Parse(comboBox.Tag.ToString())));
                    if (oldRecord != null)
                    {
                        _mapping.DeleteBitNumber(oldRecord.Id, int.Parse(comboBox.Tag.ToString()));
                        setDefaultValues();


                    }
                }


                _mappingRecordes = _mapping.ReadMappings();
                _mainWindow._mapping = _mappingRecordes;

            }

        }
    }
    private void MotChanged(object? sender, RoutedEventArgs e)
    {
        if (sender is ComboBox comboBox)
        {
            if (comboBox.SelectedItem is ComboBoxItem selectedItem)
            {
                var result = _mappingRecordes.FindAll(x => x.Address == "40004").Find(c => c.Name.ToLower() == selectedItem.Tag.ToString().ToLower());
                if (result != null)
                {
                    if (!result.BitNumbers.Contains(int.Parse(comboBox.Tag.ToString())))
                    {
                        var oldRecord = _mappingRecordes.Find(x => x.Address == "40004" && x.BitNumbers.Contains(int.Parse(comboBox.Tag.ToString())));
                        if (oldRecord != null)
                        {
                            _mapping.DeleteBitNumber(oldRecord.Id, int.Parse(comboBox.Tag.ToString()));

                        }
                        result.BitNumbers.Add(int.Parse(comboBox.Tag.ToString()));
                        _mapping.UpdateMapping(result);
                        setDefaultValues();
                    }

                }
                else
                {
                    var oldRecord = _mappingRecordes.Find(x => x.Address == "40004" && x.BitNumbers.Contains(int.Parse(comboBox.Tag.ToString())));
                    if (oldRecord != null)
                    {
                        _mapping.DeleteBitNumber(oldRecord.Id, int.Parse(comboBox.Tag.ToString()));
                        setDefaultValues();


                    }
                }


                _mappingRecordes = _mapping.ReadMappings();
                _mainWindow._mapping = _mappingRecordes;

            }

        }
    }



    private async void OnIgnoreInnerPidPopupOverlayPointerPressed(object? sender, RoutedEventArgs e)
    {
        innerPidPopupOverlay.IsVisible = false;



    } 
    private async void OnIgnorePidPopupOverlayPointerPressed(object? sender, RoutedEventArgs e)
    {
        pidPopupOverlay.IsVisible = false;



    }
    private async void YesBtnClick(object? sender, RoutedEventArgs e)
    {
        if (sender is Button button)
        {
            var configration = _configration.ReadConfigrationById(header.Tag.ToString());
            if (configration!=null)
            {

                if (string.IsNullOrEmpty(kp.Text))
                {
                    configration.kp = 0;
                }
                else
                {
                    configration.kp = Int32.Parse(kp.Text);
                }
                if (string.IsNullOrEmpty(ki.Text))
                {
                    configration.ki = 0;
                }
                else
                {
                    configration.ki = Int32.Parse(ki.Text);

                }
                if (string.IsNullOrEmpty(kd.Text))
                {
                    configration.kd = 0;
                }
                else
                {
                    configration.kd = Int32.Parse(kd.Text);

                }
                if (string.IsNullOrEmpty(kl.Text))
                {
                    configration.kl = 0;
                }
                else
                {
                    configration.kl = Int32.Parse(kl.Text);

                }

                _configration.UpdateConfigration(configration);
                _mainWindow.sendConfig = true;
                innerPidPopupOverlay.IsVisible = false;
            }

        }



    }

    private async void showPidPopUp(object? sender, RoutedEventArgs e)
    {
        pidPopupOverlay.IsVisible = true;

    } 
    private async void showInnerPid(object? sender, RoutedEventArgs e)
    {
        if (sender is Button button)
        {
            pidPopupOverlay.IsVisible = false;
            header.Text = button.Content.ToString();
            header.Tag = button.Tag;
            kp.Text = "";
            ki.Text = "";
            kd.Text = "";
            kl.Text = "";
            innerPidPopupOverlay.IsVisible = true;

        }

    }

    private void OnTextInput(object? sender, TextInputEventArgs e)
    {
        if (sender is TextBox textBox)
        {
            string newText = textBox.Text + e.Text;
            if (!Regex.IsMatch(newText, @"^\d*\.?\d*$"))
            {
                e.Handled = true;
            }
        }
    }
    private void setDefaultValues() 
    {
        _mappingRecordes = _mapping.ReadMappings();
        var allHVOComboBox= this.GetLogicalDescendants()
                   .OfType<ComboBox>()
                   .Where(cb => cb.Classes.Contains("HVO"))
                   .ToList();
        //HVO
        for (int i = 0; i < allHVOComboBox.Count; i++)
        {
            var result = _mappingRecordes.FindAll(x => x.Address == "40002" ).Find(c => c.BitNumbers.Contains(int.Parse(allHVOComboBox[i].Tag.ToString())));
            if (result != null)
            {
                allHVOComboBox[i].SelectedIndex = result.Id - 11;
            }
            else
            {
                allHVOComboBox[i].SelectedIndex = 6;

            }
        }
        // IN
        var allINComboBox = this.GetLogicalDescendants()
                 .OfType<ComboBox>()
                 .Where(cb => cb.Classes.Contains("in"))
                 .ToList();
        for (int i = 0; i < allINComboBox.Count; i++)
        {
            var result = _mappingRecordes.FindAll(x => x.Address == "30002").Find(c => c.BitNumbers.Contains(int.Parse(allINComboBox[i].Tag.ToString())));
            if (result != null)
            {
                allINComboBox[i].SelectedIndex = result.Id - 1;
            }
            else
            {
                allINComboBox[i].SelectedIndex = 3;

            }
        }

        //LOV
        var allLOVComboBox = this.GetLogicalDescendants()
                 .OfType<ComboBox>()
                 .Where(cb => cb.Classes.Contains("lov"))
                 .ToList();
        for (int i = 0; i < allLOVComboBox.Count; i++)
        {
            var result = _mappingRecordes.FindAll(x => x.Address == "40003").Find(c => c.BitNumbers.Contains(int.Parse(allLOVComboBox[i].Tag.ToString())));
            if (result != null)
            {
                allLOVComboBox[i].SelectedIndex = result.Id - 8;
            }
            else
            {
                allLOVComboBox[i].SelectedIndex = 3;

            }
        }
        //  T

        var allTComboBox = this.GetLogicalDescendants()
                  .OfType<ComboBox>()
                  .Where(cb => cb.Classes.Contains("T"))
                  .ToList();
        for (int i = 0; i < allTComboBox.Count; i++)
        {
            var result = _mappingRecordes.FindAll(x => x.Name.EndsWith("Temp")).Find(c => c.BitNumbers.Contains(int.Parse(allTComboBox[i].Tag.ToString())));

            if (result != null)
            {
                allTComboBox[i].SelectedIndex = result.Id - 4;
            }
            else
            {
                allTComboBox[i].SelectedIndex = 5;

            }
        }
        // MOT
        var allMotComboBox = this.GetLogicalDescendants()
               .OfType<ComboBox>()
               .Where(cb => cb.Classes.Contains("mot"))
               .ToList();
        for (int i = 0; i < allMotComboBox.Count; i++)
        {
            var result = _mappingRecordes.FindAll(x => x.Address == "40004").Find(c => c.BitNumbers.Contains(int.Parse(allMotComboBox[i].Tag.ToString())));
            if (result != null)
            {
                allMotComboBox[i].SelectedIndex = result.Id - 17;
            }
            else
            {
                allMotComboBox[i].SelectedIndex = 2;

            }
        }

    }
}