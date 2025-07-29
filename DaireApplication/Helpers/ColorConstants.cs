using Avalonia.Media;

namespace DaireApplication.Helpers
{
    /// <summary>
    /// Centralized color constants for the Daire Application
    /// Provides reusable color definitions to maintain consistency across the UI
    /// </summary>
    public static class ColorConstants
    {
        // Primary Application Colors
        public static class Primary
        {
            /// <summary>
            /// Primary brand color - Purple/Magenta (#A4275D)
            /// Used for active states, highlights, and primary UI elements
            /// </summary>
            public const string ActiveColor = "#A4275D";
            
            /// <summary>
            /// Secondary brand color - Gray (#666666)
            /// Used for passive/inactive states and secondary UI elements
            /// </summary>
            public const string PassiveColor = "#666666";
        }

        // Text Colors
        public static class Text
        {
            /// <summary>
            /// Primary text color - Dark gray with alpha (#ff231f20)
            /// Used for motor labels and primary text elements
            /// </summary>
            public const string PrimaryText = "#ff231f20";
            
            /// <summary>
            /// Secondary text color - Black (#231f20)
            /// Used for standard text elements
            /// </summary>
            public const string SecondaryText = "#231f20";
            
            /// <summary>
            /// Accent text color - Pink (#af196f)
            /// Used for highlighted text and accents
            /// </summary>
            public const string AccentText = "#af196f";
            
            /// <summary>
            /// Muted text color - Gray (#808080)
            /// Used for disabled or less important text
            /// </summary>
            public const string MutedText = "#808080";
            
            /// <summary>
            /// Dark gray text - (#4d4d4d)
            /// Used for secondary information
            /// </summary>
            public const string DarkGrayText = "#4d4d4d";
        }

        // Status Colors
        public static class Status
        {
            /// <summary>
            /// Success color - Green (#008000)
            /// Used for success states and positive actions
            /// </summary>
            public const string Success = "#008000";
            
            /// <summary>
            /// Warning color - Orange/Yellow
            /// Used for warning states
            /// </summary>
            public const string Warning = "#FFA500";
            
            /// <summary>
            /// Error color - Red
            /// Used for error states
            /// </summary>
            public const string Error = "#FF0000";
        }

        // Background Colors
        public static class Background
        {
            /// <summary>
            /// Light background color - Light gray (#f2f2f2)
            /// Used for footer and secondary backgrounds
            /// </summary>
            public const string Light = "#f2f2f2";
            
            /// <summary>
            /// Container background color - Very light gray (#E6E6E6)
            /// Used for containers and panels
            /// </summary>
            public const string Container = "#E6E6E6";
        }

        // Utility Methods
        /// <summary>
        /// Creates an IBrush from a color constant
        /// </summary>
        /// <param name="colorHex">The hex color string</param>
        /// <returns>An IBrush object</returns>
        public static IBrush CreateBrush(string colorHex)
        {
            return Brush.Parse(colorHex);
        }

        /// <summary>
        /// Creates an IBrush from the primary text color
        /// </summary>
        /// <returns>An IBrush for primary text</returns>
        public static IBrush PrimaryTextBrush => CreateBrush(Text.PrimaryText);

        /// <summary>
        /// Creates an IBrush from the active color
        /// </summary>
        /// <returns>An IBrush for active states</returns>
        public static IBrush ActiveColorBrush => CreateBrush(Primary.ActiveColor);

        /// <summary>
        /// Creates an IBrush from the passive color
        /// </summary>
        /// <returns>An IBrush for passive states</returns>
        public static IBrush PassiveColorBrush => CreateBrush(Primary.PassiveColor);
    }
} 