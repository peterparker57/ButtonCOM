using System;
using System.Runtime.InteropServices;

namespace ButtonCOM
{
    /// <summary>
    /// COM event interface for the ButtonCOM Control.
    /// This defines all events that can be fired to Clarion.
    /// </summary>
    [ComVisible(true)]
    [InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
    [Guid("9A49CAB8-A5F5-465E-8851-44D7809E55F1")]
    public interface IButtonCOMControlEvents
    {
        /// <summary>
        /// Fired when WebView2 is fully initialized and ready for use.
        /// </summary>
        [DispId(1)]
        void ControlReady();

        /// <summary>
        /// Fired when an error occurs.
        /// </summary>
        /// <param name="errorMessage">Description of the error</param>
        [DispId(2)]
        void ErrorOccurred(string errorMessage);

        /// <summary>
        /// Fired when the button is clicked.
        /// </summary>
        [DispId(3)]
        void ButtonClicked();

        /// <summary>
        /// Fired when the mouse enters the button area.
        /// </summary>
        [DispId(4)]
        void MouseEnter();

        /// <summary>
        /// Fired when the mouse leaves the button area.
        /// </summary>
        [DispId(5)]
        void MouseLeave();
    }
}
