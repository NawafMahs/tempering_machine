using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using System;

namespace DaireApplication.Components;

public partial class YesNoButtonPanel : UserControl
{
    // Bindable properties
    public static readonly StyledProperty<string> YesButtonTextProperty =
        AvaloniaProperty.Register<YesNoButtonPanel, string>(
            nameof(YesButtonText),
            "Yes");

    public static readonly StyledProperty<IBrush> YesButtonBackgroundProperty =
        AvaloniaProperty.Register<YesNoButtonPanel, IBrush>(
            nameof(YesButtonBackground),
            Brushes.Transparent);

    public static readonly StyledProperty<IBrush> YesButtonHoverBackgroundProperty =
        AvaloniaProperty.Register<YesNoButtonPanel, IBrush>(
            nameof(YesButtonHoverBackground),
            Brushes.Transparent);

    public static readonly StyledProperty<string> NoButtonTextProperty =
        AvaloniaProperty.Register<YesNoButtonPanel, string>(
            nameof(NoButtonText),
            "No");

    public static readonly StyledProperty<IBrush> NoButtonBackgroundProperty =
        AvaloniaProperty.Register<YesNoButtonPanel, IBrush>(
            nameof(NoButtonBackground),
            Brushes.Gray);

    public static readonly StyledProperty<IBrush> NoButtonHoverBackgroundProperty =
        AvaloniaProperty.Register<YesNoButtonPanel, IBrush>(
            nameof(NoButtonHoverBackground),
            Brushes.Gray);

    // Events
    public event EventHandler<RoutedEventArgs> YesButtonClick;
    public event EventHandler<RoutedEventArgs> NoButtonClick;

    // Properties
    public string YesButtonText
    {
        get => GetValue(YesButtonTextProperty);
        set => SetValue(YesButtonTextProperty, value);
    }

    public IBrush YesButtonBackground
    {
        get => GetValue(YesButtonBackgroundProperty);
        set => SetValue(YesButtonBackgroundProperty, value);
    }

    public IBrush YesButtonHoverBackground
    {
        get => GetValue(YesButtonHoverBackgroundProperty);
        set => SetValue(YesButtonHoverBackgroundProperty, value);
    }

    public string NoButtonText
    {
        get => GetValue(NoButtonTextProperty);
        set => SetValue(NoButtonTextProperty, value);
    }

    public IBrush NoButtonBackground
    {
        get => GetValue(NoButtonBackgroundProperty);
        set => SetValue(NoButtonBackgroundProperty, value);
    }

    public IBrush NoButtonHoverBackground
    {
        get => GetValue(NoButtonHoverBackgroundProperty);
        set => SetValue(NoButtonHoverBackgroundProperty, value);
    }

    public YesNoButtonPanel()
    {
        InitializeComponent();

        // Hook up event handlers
        var yesButton = this.FindControl<Button>("PART_YesButton");
        var noButton = this.FindControl<Button>("PART_NoButton");

        yesButton.Click += (sender, e) => YesButtonClick?.Invoke(this, e);
        noButton.Click += (sender, e) => NoButtonClick?.Invoke(this, e);
    }
}