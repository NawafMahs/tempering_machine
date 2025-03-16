using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using DaireApplication.DataBase;
using DaireApplication.Views;
using static DaireApplication.Views.MainWindow;

namespace DaireApplication;

public partial class AdvanceSettings : UserControl
{
    public HVOTable _hvoTable ;
    public AdvanceSettings()
    {
        InitializeComponent();
        _hvoTable = new HVOTable();
    }

//    private void HVOChanged(object sender, SelectionChangedEventArgs e)
//    {
//        if (sender is ComboBox comboBox)
//        {
//            if (comboBox.SelectedItem is ComboBoxItem selectedItem)
//            {
//                // Get the displayed content
//                string selectedContent = selectedItem.Content.ToString();
//                _hvoTable = _hvoTable.ReadHVOByName(selectedItem.Content.ToString());
//                if (_hvoTable.bitNumbers.Contains(int.Parse(selectedItem.Tag.ToString()))
//)
//                {
//                    _hvoTable.bitNumbers.Add(int.Parse(selectedItem.Tag.ToString()));
//                    _hvoTable.UpdateHVOByName(_hvoTable.Name, _hvoTable);

//                }

//                // Get the associated id (stored in Tag)
//                string idValue = selectedItem.Tag.ToString();

//            }
           
//        }
//    }


    private void HVOChanged(object? sender, RoutedEventArgs e)
    {
        if (sender is ComboBox comboBox)
        {
            if (comboBox.SelectedItem is ComboBoxItem selectedItem)
            {
                // Get the displayed content
                _hvoTable=new HVOTable();   
                string selectedContent = selectedItem.Content.ToString();
                var result = _hvoTable.ReadHVOByName(selectedItem.Content.ToString());
                if (result!=null)
                {
                    if (!result.bitNumbers.Contains(int.Parse(comboBox.Tag.ToString()))
)
                    {
                        result.bitNumbers.Add(int.Parse(comboBox.Tag.ToString()));
                        result.UpdateHVOByName(result.Name, result);

                    }
                }
                


            }

        }
    }

}