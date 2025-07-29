using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Avalonia;
using System;

namespace DaireApplication.Controls;

public partial class YesNoButtons : UserControl
{
    // Events
    public event EventHandler<RoutedEventArgs>? YesButtonClick;
    public event EventHandler<RoutedEventArgs>? NoButtonClick;

    // Simple properties for customization
    public string YesButtonText { get; set; } = "Yes";
    public string NoButtonText { get; set; } = "No";

    public YesNoButtons()
    {
        InitializeComponent();
        // Set default text after initialization
        this.AttachedToVisualTree += (sender, e) => UpdateButtonText();
    }

    private void UpdateButtonText()
    {
        try
        {
            if (YesButton != null)
            {
                YesButton.Content = YesButtonText;
            }
            
            if (NoButton != null)
            {
                NoButton.Content = NoButtonText;
            }
        }
        catch (Exception ex)
        {
            // Handle any initialization errors gracefully
            System.Diagnostics.Debug.WriteLine($"Error updating button text: {ex.Message}");
        }
    }

    private void YesButton_Click(object sender, RoutedEventArgs e)
    {
        YesButtonClick?.Invoke(this, e);
    }

    private void NoButton_Click(object sender, RoutedEventArgs e)
    {
        NoButtonClick?.Invoke(this, e);
    }
} 