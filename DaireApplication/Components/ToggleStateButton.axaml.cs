using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Shapes;
using Avalonia.Interactivity;
using Avalonia.Media;
using DaireApplication.Helpers;
using System;

namespace DaireApplication.Components;

public partial class ToggleStateButton : UserControl
{
    // Styled properties for data binding
    public static readonly StyledProperty<string> TitleProperty =
        AvaloniaProperty.Register<ToggleStateButton, string>(nameof(Title), "COMPONENT");

    public static readonly StyledProperty<bool> IsOnProperty =
        AvaloniaProperty.Register<ToggleStateButton, bool>(nameof(IsOn), false);

    public static readonly StyledProperty<string> ActiveColorProperty =
        AvaloniaProperty.Register<ToggleStateButton, string>(nameof(ActiveColor), ColorConstants.Primary.ActiveColor);

    public static readonly StyledProperty<string> PassiveColorProperty =
        AvaloniaProperty.Register<ToggleStateButton, string>(nameof(PassiveColor), ColorConstants.Primary.PassiveColor);

    public static readonly StyledProperty<bool> DisableHoverProperty =
        AvaloniaProperty.Register<ToggleStateButton, bool>(nameof(DisableHover), false);

    public static readonly StyledProperty<string> CustomBackgroundProperty =
        AvaloniaProperty.Register<ToggleStateButton, string>(nameof(CustomBackground), "#E6E6E6");

    // Public properties
    public string Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public bool IsOn
    {
        get => GetValue(IsOnProperty);
        set => SetValue(IsOnProperty, value);
    }

    public string ActiveColor
    {
        get => GetValue(ActiveColorProperty);
        set => SetValue(ActiveColorProperty, value);
    }

    public string PassiveColor
    {
        get => GetValue(PassiveColorProperty);
        set => SetValue(PassiveColorProperty, value);
    }

    public bool DisableHover
    {
        get => GetValue(DisableHoverProperty);
        set => SetValue(DisableHoverProperty, value);
    }

    public string CustomBackground
    {
        get => GetValue(CustomBackgroundProperty);
        set => SetValue(CustomBackgroundProperty, value);
    }

    // Event for state change
    public event EventHandler<ToggleStateChangedEventArgs>? StateChanged;

    // Public properties to access internal controls
    public StackPanel MainStackPanelControl => MainStackPanel;
    public Button MainButtonControl => MainButton;
    public Label TitleLabelControl => TitleLabel;
    public Label StateLabelControl => StateLabel;
    public Rectangle UnderlineRectangleControl => UnderlineRectangle;

    public ToggleStateButton()
    {
        InitializeComponent();

        // Subscribe to property changes
        TitleProperty.Changed.Subscribe(OnTitleChanged);
        IsOnProperty.Changed.Subscribe(OnIsOnChanged);
        ActiveColorProperty.Changed.Subscribe(OnColorChanged);
        PassiveColorProperty.Changed.Subscribe(OnColorChanged);
        DisableHoverProperty.Changed.Subscribe(OnDisableHoverChanged);
        CustomBackgroundProperty.Changed.Subscribe(OnCustomBackgroundChanged);

        // Subscribe to button click
        MainButton.Click += OnButtonClick;

        // Set initial title value
        if (TitleLabel != null)
        {
            TitleLabel.Content = Title;
        }

        // Initialize the display
        UpdateDisplay();
        UpdateHoverState();
        UpdateBackground();
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        
        // Ensure title is set when template is applied
        if (TitleLabel != null)
        {
            TitleLabel.Content = Title;
        }
        
        // Ensure display is updated
        UpdateDisplay();
        UpdateHoverState();
        UpdateBackground();
    }

    private void OnTitleChanged(AvaloniaPropertyChangedEventArgs<string> e)
    {
        if (TitleLabel != null)
        {
            TitleLabel.Content = e.NewValue.Value;
        }
    }

    private void OnIsOnChanged(AvaloniaPropertyChangedEventArgs<bool> e)
    {
        UpdateDisplay();
    }

    private void OnColorChanged(AvaloniaPropertyChangedEventArgs<string> e)
    {
        UpdateDisplay();
    }

    private void OnDisableHoverChanged(AvaloniaPropertyChangedEventArgs<bool> e)
    {
        UpdateHoverState();
    }

    private void OnCustomBackgroundChanged(AvaloniaPropertyChangedEventArgs<string> e)
    {
        UpdateBackground();
    }

    private void OnButtonClick(object? sender, RoutedEventArgs e)
    {
        // Toggle the state
        IsOn = !IsOn;

        // Raise the state changed event
        StateChanged?.Invoke(this, new ToggleStateChangedEventArgs(Title, IsOn));
    }

    private void UpdateDisplay()
    {
        if (StateLabel != null && UnderlineRectangle != null)
        {
            StateLabel.Content = UIConstants.GetStateString(IsOn);
            UnderlineRectangle.Fill = Brush.Parse(IsOn ? ActiveColor : PassiveColor);
        }
    }

    private void UpdateHoverState()
    {
        if (MainButton != null)
        {
            if (DisableHover)
            {
                MainButton.Classes.Add("RecipeRunning");
            }
            else
            {
                MainButton.Classes.Remove("RecipeRunning");
            }
        }
    }

    private void UpdateBackground()
    {
        if (MainButton != null)
        {
            if (!string.IsNullOrEmpty(CustomBackground))
            {
                MainButton.Background = Brush.Parse(CustomBackground);
            }
            else
            {
                // Use default background if no custom background is set
                MainButton.Background = Brush.Parse("#E6E6E6");
            }
        }
    }

    /// <summary>
    /// Manually set the state without triggering the StateChanged event
    /// </summary>
    /// <param name="isOn">The new state</param>
    public void SetStateWithoutEvent(bool isOn)
    {
        SetValue(IsOnProperty, isOn);
    }

    /// <summary>
    /// Get the current state text (ON/OFF)
    /// </summary>
    public string StateText => UIConstants.GetStateString(IsOn);
}

// Event args for state change
public class ToggleStateChangedEventArgs : EventArgs
{
    public string ComponentName { get; }
    public bool IsOn { get; }
    public string NewState => UIConstants.GetStateString(IsOn);

    public ToggleStateChangedEventArgs(string componentName, bool isOn)
    {
        ComponentName = componentName;
        IsOn = isOn;
    }
}
