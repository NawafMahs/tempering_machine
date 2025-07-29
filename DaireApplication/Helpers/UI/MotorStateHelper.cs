using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Media;

namespace DaireApplication.Helpers.UI;

public class MotorStateHelper
{

    // Updates the motor state by changing label content and rectangle fill color
    public static void UpdateMotorState(Label label, Rectangle rectangle, bool allBitsOn, string activeColor, string passiveColor)
    {
        if (label is null || rectangle is null) return;

        // Update the label content based on motor state
        label.Content = allBitsOn ? UIConstants.States.On : UIConstants.States.Off;
        label.Foreground = ColorConstants.PrimaryTextBrush;

        // Update the rectangle's fill color based on motor state (active or passive)
        rectangle.Fill = Brush.Parse(allBitsOn ? activeColor : passiveColor);
    }

    // Optional: Flash the motor state to indicate an active state or special condition
    public static void FlashMotorState(Label label, Rectangle rectangle, bool allBitsOn, string activeColor, string passiveColor)
    {
        if (label == null || rectangle == null) return;

        // If motor is on, flash the color to active; if off, flash to passive
        label.Content = allBitsOn ? UIConstants.States.On : UIConstants.States.Off;
        rectangle.Fill = Brush.Parse(allBitsOn ? activeColor : passiveColor);

        // You can add additional flashing behavior here, like animating the rectangle
    }

    // This helper method could be used when you need to reset or update multiple motor states simultaneously
    public static void UpdateMotorStates(Label label, Rectangle rectangle, bool motorState, string activeColor, string passiveColor)
    {
        if (label == null || rectangle == null) return;

        label.Content = motorState ? UIConstants.States.On : UIConstants.States.Off;
        label.Foreground = ColorConstants.PrimaryTextBrush;
        rectangle.Fill = Brush.Parse(motorState ? activeColor : passiveColor);
    }

    // Helper method to toggle motor state for buttons or other UI actions
    public static void ToggleMotorState(Label label, Rectangle rectangle, bool currentState, string activeColor, string passiveColor)
    {
        bool newState = !currentState; // Toggle state: On to Off or Off to On

        label.Content = newState ? UIConstants.States.On : UIConstants.States.Off;
        label.Foreground = ColorConstants.PrimaryTextBrush;
        rectangle.Fill = Brush.Parse(newState ? activeColor : passiveColor);
    }

}
public class UIUpdateHelper
{

}
