using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using System;
using System.Globalization;

namespace DaireApplication.Components;

public partial class TemperatureDisplay : UserControl
{
    // Styled properties for data binding
    public static readonly StyledProperty<string> TitleProperty =
        AvaloniaProperty.Register<TemperatureDisplay, string>(nameof(Title), "TEMP");

    public static readonly StyledProperty<double> TemperatureValueProperty =
        AvaloniaProperty.Register<TemperatureDisplay, double>(nameof(TemperatureValue), -100.0);



    public static readonly StyledProperty<string> TitleForegroundProperty =
        AvaloniaProperty.Register<TemperatureDisplay, string>(nameof(TitleForeground), "#8D8D8D");

    public static readonly StyledProperty<string> ValueForegroundProperty =
        AvaloniaProperty.Register<TemperatureDisplay, string>(nameof(ValueForeground), "#262223");

    public static readonly StyledProperty<string> BackgroundColorProperty =
        AvaloniaProperty.Register<TemperatureDisplay, string>(nameof(BackgroundColor), "#E6E6E6");

    public static readonly StyledProperty<double> TitleFontSizeProperty =
        AvaloniaProperty.Register<TemperatureDisplay, double>(nameof(TitleFontSize), 15.5);

    public static readonly StyledProperty<double> ValueFontSizeProperty =
        AvaloniaProperty.Register<TemperatureDisplay, double>(nameof(ValueFontSize), 35.0);



    public static readonly StyledProperty<int> DecimalPlacesProperty =
        AvaloniaProperty.Register<TemperatureDisplay, int>(nameof(DecimalPlaces), 1);

    // Public properties
    public string Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public double TemperatureValue
    {
        get => GetValue(TemperatureValueProperty);
        set => SetValue(TemperatureValueProperty, value);
    }



    public string TitleForeground
    {
        get => GetValue(TitleForegroundProperty);
        set => SetValue(TitleForegroundProperty, value);
    }

    public string ValueForeground
    {
        get => GetValue(ValueForegroundProperty);
        set => SetValue(ValueForegroundProperty, value);
    }

    public string BackgroundColor
    {
        get => GetValue(BackgroundColorProperty);
        set => SetValue(BackgroundColorProperty, value);
    }

    public double TitleFontSize
    {
        get => GetValue(TitleFontSizeProperty);
        set => SetValue(TitleFontSizeProperty, value);
    }

    public double ValueFontSize
    {
        get => GetValue(ValueFontSizeProperty);
        set => SetValue(ValueFontSizeProperty, value);
    }



    public int DecimalPlaces
    {
        get => GetValue(DecimalPlacesProperty);
        set => SetValue(DecimalPlacesProperty, value);
    }

    // Public properties to access internal controls
    public Button MainButtonControl => MainButton;
    public StackPanel MainStackPanelControl => MainStackPanel;
    public Label TitleLabelControl => TitleLabel;
    public Label ValueLabelControl => ValueLabel;


    public TemperatureDisplay()
    {
        InitializeComponent();
        
        // Subscribe to property changes
        TitleProperty.Changed.Subscribe(OnTitleChanged);
        TemperatureValueProperty.Changed.Subscribe(OnTemperatureValueChanged);
        TitleForegroundProperty.Changed.Subscribe(OnTitleForegroundChanged);
        ValueForegroundProperty.Changed.Subscribe(OnValueForegroundChanged);
        BackgroundColorProperty.Changed.Subscribe(OnBackgroundColorChanged);
        TitleFontSizeProperty.Changed.Subscribe(OnTitleFontSizeChanged);
        ValueFontSizeProperty.Changed.Subscribe(OnValueFontSizeChanged);
        DecimalPlacesProperty.Changed.Subscribe(OnDecimalPlacesChanged);
        
        // Initialize the display
        UpdateDisplay();
    }

    private void OnTitleChanged(AvaloniaPropertyChangedEventArgs<string> e)
    {
        if (TitleLabel != null)
        {
            TitleLabel.Content = e.NewValue.Value;
        }
    }

    private void OnTemperatureValueChanged(AvaloniaPropertyChangedEventArgs<double> e)
    {
        UpdateTemperatureDisplay();
    }



    private void OnTitleForegroundChanged(AvaloniaPropertyChangedEventArgs<string> e)
    {
        if (TitleLabel != null)
        {
            TitleLabel.Foreground = Brush.Parse(e.NewValue.Value);
        }
    }

    private void OnValueForegroundChanged(AvaloniaPropertyChangedEventArgs<string> e)
    {
        if (ValueLabel != null)
        {
            var brush = Brush.Parse(e.NewValue.Value);
            ValueLabel.Foreground = brush;
        }
    }

    private void OnBackgroundColorChanged(AvaloniaPropertyChangedEventArgs<string> e)
    {
        // Update the button style background
        UpdateBackgroundColor();
    }

    private void OnTitleFontSizeChanged(AvaloniaPropertyChangedEventArgs<double> e)
    {
        if (TitleLabel != null)
        {
            TitleLabel.FontSize = e.NewValue.Value;
        }
    }

    private void OnValueFontSizeChanged(AvaloniaPropertyChangedEventArgs<double> e)
    {
        if (ValueLabel != null)
        {
            ValueLabel.FontSize = e.NewValue.Value;
        }
    }



    private void OnDecimalPlacesChanged(AvaloniaPropertyChangedEventArgs<int> e)
    {
        UpdateTemperatureDisplay();
    }

    private void UpdateDisplay()
    {
        if (TitleLabel != null && ValueLabel != null)
        {
            // Update all properties
            TitleLabel.Content = Title;
            TitleLabel.FontSize = TitleFontSize;
            TitleLabel.Foreground = Brush.Parse(TitleForeground);

            ValueLabel.FontSize = ValueFontSize;
            ValueLabel.Foreground = Brush.Parse(ValueForeground);

            UpdateTemperatureDisplay();
            UpdateBackgroundColor();
        }
    }

    private void UpdateTemperatureDisplay()
    {
        if (ValueLabel != null)
        {
            string format = DecimalPlaces > 0 ? $"F{DecimalPlaces}" : "F0";
            ValueLabel.Content = TemperatureValue.ToString(format, CultureInfo.InvariantCulture) + "°C";
        }
    }

    private void UpdateBackgroundColor()
    {
        // Simplified background color update - will use default styling for now
        // More complex styling can be added later if needed
    }

    /// <summary>
    /// Updates the temperature value with formatting
    /// </summary>
    /// <param name="value">The temperature value to display</param>
    public void SetTemperature(double value)
    {
        TemperatureValue = value;
    }

    /// <summary>
    /// Gets the formatted temperature string
    /// </summary>
    public string FormattedTemperature => 
        TemperatureValue.ToString(DecimalPlaces > 0 ? $"F{DecimalPlaces}" : "F0", CultureInfo.InvariantCulture);
}
