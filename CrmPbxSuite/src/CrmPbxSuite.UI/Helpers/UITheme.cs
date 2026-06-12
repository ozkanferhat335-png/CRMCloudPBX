using System.Drawing;

namespace CrmPbxSuite.UI.Helpers
{
    /// <summary>
    /// Uygulama genelinde kullanılan renk ve font teması.
    /// </summary>
    public static class UITheme
    {
        // Primary Colors
        public static readonly Color Primary = Color.FromArgb(41, 128, 185);       // Blue
        public static readonly Color PrimaryDark = Color.FromArgb(21, 67, 96);     // Dark Blue
        public static readonly Color PrimaryLight = Color.FromArgb(133, 193, 233); // Light Blue
        public static readonly Color Secondary = Color.FromArgb(39, 174, 96);      // Green
        public static readonly Color Danger = Color.FromArgb(231, 76, 60);         // Red
        public static readonly Color Warning = Color.FromArgb(243, 156, 18);       // Orange
        public static readonly Color Info = Color.FromArgb(52, 152, 219);          // Info Blue

        // Background Colors
        public static readonly Color Background = Color.FromArgb(236, 240, 241);   // Light Gray
        public static readonly Color Surface = Color.White;
        public static readonly Color SidebarBg = Color.FromArgb(44, 62, 80);       // Dark Navy
        public static readonly Color SidebarHover = Color.FromArgb(52, 73, 94);
        public static readonly Color SidebarActive = Color.FromArgb(41, 128, 185);

        // Text Colors
        public static readonly Color TextPrimary = Color.FromArgb(44, 62, 80);
        public static readonly Color TextSecondary = Color.FromArgb(127, 140, 141);
        public static readonly Color TextLight = Color.White;
        public static readonly Color TextMuted = Color.FromArgb(149, 165, 166);

        // Border
        public static readonly Color Border = Color.FromArgb(189, 195, 199);
        public static readonly Color BorderLight = Color.FromArgb(220, 221, 225);

        // Status Colors
        public static readonly Color StatusActive = Color.FromArgb(39, 174, 96);
        public static readonly Color StatusPassive = Color.FromArgb(149, 165, 166);
        public static readonly Color StatusDanger = Color.FromArgb(231, 76, 60);
        public static readonly Color StatusWarning = Color.FromArgb(243, 156, 18);

        // Fonts
        public static readonly Font FontTitle = new Font("Segoe UI", 18f, FontStyle.Bold);
        public static readonly Font FontHeader = new Font("Segoe UI", 12f, FontStyle.Bold);
        public static readonly Font FontSubHeader = new Font("Segoe UI", 10f, FontStyle.Bold);
        public static readonly Font FontNormal = new Font("Segoe UI", 9f);
        public static readonly Font FontSmall = new Font("Segoe UI", 8f);
        public static readonly Font FontBold = new Font("Segoe UI", 9f, FontStyle.Bold);
        public static readonly Font FontSidebar = new Font("Segoe UI", 10f);
        public static readonly Font FontSidebarBold = new Font("Segoe UI", 10f, FontStyle.Bold);

        // Sizes
        public const int SidebarWidth = 220;
        public const int HeaderHeight = 60;
        public const int StatusBarHeight = 25;
        public const int CardPadding = 15;
        public const int ControlHeight = 32;
    }
}
