using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.LogicalTree;
using Avalonia.Markup.Xaml;
using DaireApplication.DataBase;
using DaireApplication.Views;
using System.Collections.Generic;
using System.Linq;
using static DaireApplication.Views.MainWindow;

namespace DaireApplication;

public partial class AdvanceSettings : UserControl
{
    public HVOTable _hvoTable ;
    public List<HVOTable> _allHVORecordes;
    public Mapping _mapping;
    public List<Mapping> _mappingRecordes;
    public AdvanceSettings()
    {
        InitializeComponent();
        _hvoTable = new HVOTable();
        _allHVORecordes = _hvoTable.ReadHVORecords();
        _mapping = new Mapping();
        _mappingRecordes = _mapping.ReadMappings();

        setDefaultValues();
    }
    private void HVOChanged(object? sender, RoutedEventArgs e)
    {
        if (sender is ComboBox comboBox)
        {
            if (comboBox.SelectedItem is ComboBoxItem selectedItem)
            {
                // Get the displayed content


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
                //_hvoTable=new HVOTable();   
                //string selectedContent = selectedItem.Content.ToString();
                //var result = _hvoTable.ReadHVOByName(selectedItem.Content.ToString());
                //if (result!=null)
                //{
                //    if (!result.bitNumbers.Contains(int.Parse(comboBox.Tag.ToString())))
                //    {
                //        _hvoTable.DeleteBitNumberFromHVO(int.Parse(comboBox.Tag.ToString()));
                //        result.bitNumbers.Add(int.Parse(comboBox.Tag.ToString()));
                //        result.UpdateHVOByName(result.Name, result);
                //    }
                //}
            }

        }
    }


    private void setDefaultValues() 
    {
        var allHVOComboBox= this.GetLogicalDescendants()
                   .OfType<ComboBox>()
                   .Where(cb => cb.Classes.Contains("HVO"))
                   .ToList();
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
        //for (int i = 0; i < allHVOComboBox.Count; i++)
        //{
        //   var result= _allHVORecordes.Find(c => c.bitNumbers.Contains(int.Parse(allHVOComboBox[i].Tag.ToString())));
        //    if (result != null) 
        //    {
        //        allHVOComboBox[i].SelectedIndex = result.Id-1;
        //    }
        //    else
        //    {
        //        allHVOComboBox[i].SelectedIndex = _allHVORecordes.Max(c=>c.Id)+1;

        //    }
        //}
        //_allHVORecordes   
    }
}