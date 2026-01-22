using System;
using System.Runtime.InteropServices;

namespace ButtonCOM
{
    /// <summary>
    /// Main COM interface for the ButtonCOM Control.
    /// This defines all properties and methods that Clarion can call.
    /// </summary>
    [ComVisible(true)]
    [Guid("9A52E264-410F-4597-9BED-2430B6F68013")]
    [InterfaceType(ComInterfaceType.InterfaceIsDual)]
    public interface IButtonCOMControl
    {
        #region Properties

        /// <summary>
        /// Gets whether WebView2 is fully initialized and ready.
        /// </summary>
        [DispId(1)]
        bool IsReady { get; }

        /// <summary>
        /// Gets the last error message.
        /// </summary>
        [DispId(2)]
        string LastError { get; }

        /// <summary>
        /// Gets or sets the button text.
        /// </summary>
        [DispId(3)]
        string Text { get; set; }

        /// <summary>
        /// Gets or sets the button background color (CSS color format, e.g., "#3498db" or "blue").
        /// </summary>
        [DispId(4)]
        string BackgroundColor { get; set; }

        /// <summary>
        /// Gets or sets the button text color (CSS color format).
        /// </summary>
        [DispId(5)]
        string TextColor { get; set; }

        /// <summary>
        /// Gets or sets the button hover background color (CSS color format).
        /// </summary>
        [DispId(6)]
        string HoverColor { get; set; }

        /// <summary>
        /// Gets or sets the button font size in pixels.
        /// </summary>
        [DispId(7)]
        int FontSize { get; set; }

        /// <summary>
        /// Gets or sets the button font family (CSS font-family format).
        /// </summary>
        [DispId(8)]
        string FontFamily { get; set; }

        /// <summary>
        /// Gets or sets the button border radius in pixels (for rounded corners).
        /// </summary>
        [DispId(9)]
        int BorderRadius { get; set; }

        /// <summary>
        /// Gets or sets whether the button is enabled.
        /// </summary>
        [DispId(10)]
        bool Enabled { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Updates the button appearance with current property values.
        /// Call this after changing multiple properties for a single repaint.
        /// </summary>
        [DispId(20)]
        void UpdateAppearance();

        /// <summary>
        /// Displays control name and version information in a MessageBox.
        /// </summary>
        [DispId(21)]
        void About();

        #endregion
    }
}
