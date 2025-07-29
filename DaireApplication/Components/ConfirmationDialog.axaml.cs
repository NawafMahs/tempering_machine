using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using System;

namespace DaireApplication.Components;

public partial class ConfirmationDialog : UserControl
{
    #region Styled Properties

    // Visibility property
    public static readonly StyledProperty<bool> IsVisibleProperty =
        AvaloniaProperty.Register<ConfirmationDialog, bool>(
            nameof(IsVisible),
            false);

    // Dialog content properties
    public static readonly StyledProperty<string> TitleProperty =
        AvaloniaProperty.Register<ConfirmationDialog, string>(
            nameof(Title),
            "Confirmation");

    public static readonly StyledProperty<string> MessageProperty =
        AvaloniaProperty.Register<ConfirmationDialog, string>(
            nameof(Message),
            "Are you sure?");

    // Button text properties
    public static readonly StyledProperty<string> YesButtonTextProperty =
        AvaloniaProperty.Register<ConfirmationDialog, string>(
            nameof(YesButtonText),
            "Yes");

    public static readonly StyledProperty<string> NoButtonTextProperty =
        AvaloniaProperty.Register<ConfirmationDialog, string>(
            nameof(NoButtonText),
            "No");

    // Styling properties
    public static readonly StyledProperty<IBrush> OverlayBackgroundProperty =
        AvaloniaProperty.Register<ConfirmationDialog, IBrush>(
            nameof(OverlayBackground),
            new SolidColorBrush(Color.FromArgb(128, 0, 0, 0))); // #80000000

    public static readonly StyledProperty<IBrush> DialogBackgroundProperty =
        AvaloniaProperty.Register<ConfirmationDialog, IBrush>(
            nameof(DialogBackground),
            Brushes.White);

    public static readonly StyledProperty<IBrush> BorderBrushProperty =
        AvaloniaProperty.Register<ConfirmationDialog, IBrush>(
            nameof(BorderBrush),
            new SolidColorBrush(Color.FromArgb(255, 204, 204, 204))); // #CCC

    public static readonly StyledProperty<CornerRadius> CornerRadiusProperty =
        AvaloniaProperty.Register<ConfirmationDialog, CornerRadius>(
            nameof(CornerRadius),
            new CornerRadius(10));

    // Title styling
    public static readonly StyledProperty<double> TitleFontSizeProperty =
        AvaloniaProperty.Register<ConfirmationDialog, double>(
            nameof(TitleFontSize),
            20);

    public static readonly StyledProperty<IBrush> TitleForegroundProperty =
        AvaloniaProperty.Register<ConfirmationDialog, IBrush>(
            nameof(TitleForeground),
            Brushes.Red);

    // Message styling
    public static readonly StyledProperty<double> MessageFontSizeProperty =
        AvaloniaProperty.Register<ConfirmationDialog, double>(
            nameof(MessageFontSize),
            16);

    public static readonly StyledProperty<IBrush> MessageForegroundProperty =
        AvaloniaProperty.Register<ConfirmationDialog, IBrush>(
            nameof(MessageForeground),
            new SolidColorBrush(Color.FromArgb(255, 51, 51, 51))); // #333

    // Button styling
    public static readonly StyledProperty<IBrush> YesButtonBackgroundProperty =
        AvaloniaProperty.Register<ConfirmationDialog, IBrush>(
            nameof(YesButtonBackground),
            new SolidColorBrush(Color.FromArgb(255, 164, 39, 93))); // #A4275D

    public static readonly StyledProperty<IBrush> YesButtonHoverBackgroundProperty =
        AvaloniaProperty.Register<ConfirmationDialog, IBrush>(
            nameof(YesButtonHoverBackground),
            new SolidColorBrush(Color.FromArgb(255, 164, 39, 93))); // #A4275D

    public static readonly StyledProperty<IBrush> NoButtonBackgroundProperty =
        AvaloniaProperty.Register<ConfirmationDialog, IBrush>(
            nameof(NoButtonBackground),
            Brushes.Gray);

    public static readonly StyledProperty<IBrush> NoButtonHoverBackgroundProperty =
        AvaloniaProperty.Register<ConfirmationDialog, IBrush>(
            nameof(NoButtonHoverBackground),
            Brushes.Gray);

    #endregion

    #region Properties

    public bool IsVisible
    {
        get => GetValue(IsVisibleProperty);
        set => SetValue(IsVisibleProperty, value);
    }

    public string Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public string Message
    {
        get => GetValue(MessageProperty);
        set => SetValue(MessageProperty, value);
    }

    public string YesButtonText
    {
        get => GetValue(YesButtonTextProperty);
        set => SetValue(YesButtonTextProperty, value);
    }

    public string NoButtonText
    {
        get => GetValue(NoButtonTextProperty);
        set => SetValue(NoButtonTextProperty, value);
    }

    public IBrush OverlayBackground
    {
        get => GetValue(OverlayBackgroundProperty);
        set => SetValue(OverlayBackgroundProperty, value);
    }

    public IBrush DialogBackground
    {
        get => GetValue(DialogBackgroundProperty);
        set => SetValue(DialogBackgroundProperty, value);
    }

    public IBrush BorderBrush
    {
        get => GetValue(BorderBrushProperty);
        set => SetValue(BorderBrushProperty, value);
    }

    public CornerRadius CornerRadius
    {
        get => GetValue(CornerRadiusProperty);
        set => SetValue(CornerRadiusProperty, value);
    }

    public double TitleFontSize
    {
        get => GetValue(TitleFontSizeProperty);
        set => SetValue(TitleFontSizeProperty, value);
    }

    public IBrush TitleForeground
    {
        get => GetValue(TitleForegroundProperty);
        set => SetValue(TitleForegroundProperty, value);
    }

    public double MessageFontSize
    {
        get => GetValue(MessageFontSizeProperty);
        set => SetValue(MessageFontSizeProperty, value);
    }

    public IBrush MessageForeground
    {
        get => GetValue(MessageForegroundProperty);
        set => SetValue(MessageForegroundProperty, value);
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

    #endregion

    #region Events

    /// <summary>
    /// Fired when the Yes button is clicked
    /// </summary>
    public event EventHandler<RoutedEventArgs> YesButtonClick;

    /// <summary>
    /// Fired when the No button is clicked
    /// </summary>
    public event EventHandler<RoutedEventArgs> NoButtonClick;

    /// <summary>
    /// Fired when the overlay is clicked (typically to close the dialog)
    /// </summary>
    public event EventHandler<PointerPressedEventArgs> OverlayClick;

    /// <summary>
    /// Fired when the close button (X) is clicked
    /// </summary>
    public event EventHandler<RoutedEventArgs> CloseButtonClick;

    #endregion

    #region Constructor

    public ConfirmationDialog()
    {
        InitializeComponent();
        SetupEventHandlers();
    }

    #endregion

    #region Private Methods

    private void SetupEventHandlers()
    {
        // Get control references
        var yesButton = this.FindControl<Button>("PART_YesButton");
        var noButton = this.FindControl<Button>("PART_NoButton");
        var closeButton = this.FindControl<Button>("PART_CloseButton");
        var overlay = this.FindControl<Border>("PART_Overlay");

        // Hook up event handlers
        if (yesButton != null)
            yesButton.Click += OnYesButtonClick;

        if (noButton != null)
            noButton.Click += OnNoButtonClick;

        if (closeButton != null)
            closeButton.Click += OnCloseButtonClick;

        if (overlay != null)
            overlay.PointerPressed += OnOverlayPointerPressed;
    }

    private void OnYesButtonClick(object sender, RoutedEventArgs e)
    {
        YesButtonClick?.Invoke(this, e);
    }

    private void OnNoButtonClick(object sender, RoutedEventArgs e)
    {
        NoButtonClick?.Invoke(this, e);
    }

    private void OnCloseButtonClick(object sender, RoutedEventArgs e)
    {
        CloseButtonClick?.Invoke(this, e);
    }

    private void OnOverlayPointerPressed(object sender, PointerPressedEventArgs e)
    {
        // Only handle clicks on the overlay itself, not on child elements
        if (e.Source == sender)
        {
            OverlayClick?.Invoke(this, e);
        }
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Shows the confirmation dialog
    /// </summary>
    public void Show()
    {
        IsVisible = true;
    }

    /// <summary>
    /// Hides the confirmation dialog
    /// </summary>
    public void Hide()
    {
        IsVisible = false;
    }

    /// <summary>
    /// Shows the dialog with custom title and message
    /// </summary>
    /// <param name="title">The dialog title</param>
    /// <param name="message">The dialog message</param>
    public void Show(string title, string message)
    {
        Title = title;
        Message = message;
        Show();
    }

    #endregion
} 