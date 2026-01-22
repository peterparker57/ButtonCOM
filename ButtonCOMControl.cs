using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using Newtonsoft.Json;

namespace ButtonCOM
{
    /// <summary>
    /// Host object for JavaScript to C# communication.
    /// Exposed to JavaScript via window.chrome.webview.hostObjects.ButtonCOMHost
    /// </summary>
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    public class ButtonCOMHostObject
    {
        private readonly ButtonCOMControl _control;

        public ButtonCOMHostObject(ButtonCOMControl control)
        {
            _control = control;
        }

        /// <summary>
        /// Called from JavaScript when the button is clicked.
        /// </summary>
        public void OnButtonClick()
        {
            try
            {
                _control.HandleButtonClick();
            }
            catch (Exception ex)
            {
                _control.SetError($"OnButtonClick error: {ex.Message}");
            }
        }

        /// <summary>
        /// Called from JavaScript when mouse enters the button.
        /// </summary>
        public void OnMouseEnter()
        {
            try
            {
                _control.HandleMouseEnter();
            }
            catch (Exception ex)
            {
                _control.SetError($"OnMouseEnter error: {ex.Message}");
            }
        }

        /// <summary>
        /// Called from JavaScript when mouse leaves the button.
        /// </summary>
        public void OnMouseLeave()
        {
            try
            {
                _control.HandleMouseLeave();
            }
            catch (Exception ex)
            {
                _control.SetError($"OnMouseLeave error: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// WebView2 COM Control implementation for Clarion.
    /// A styled button with customizable colors, fonts, and hover effects.
    /// </summary>
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.None)]
    [Guid("B2E286B0-FE04-4F6F-9EE1-6DB673F28A4C")]
    [ComSourceInterfaces(typeof(IButtonCOMControlEvents))]
    [ProgId("ButtonCOM.ButtonCOMControl")]
    public partial class ButtonCOMControl : UserControl, IButtonCOMControl
    {
        #region Fields

        private WebView2 _webView;
        private ButtonCOMHostObject _hostObject;
        private bool _isReady;
        private string _lastError;
        private bool _isInitialized;

        // Button properties
        private string _text = "Click Me";
        private string _backgroundColor = "#3498db";
        private string _textColor = "#ffffff";
        private string _hoverColor = "#2980b9";
        private int _fontSize = 16;
        private string _fontFamily = "Segoe UI, Arial, sans-serif";
        private int _borderRadius = 8;
        private bool _enabled = true;

        #endregion

        #region COM Event Delegates

        /// <summary>
        /// Delegate for ControlReady event.
        /// </summary>
        public delegate void ControlReadyDelegate();

        /// <summary>
        /// Delegate for ErrorOccurred event.
        /// </summary>
        public delegate void ErrorOccurredDelegate(string errorMessage);

        /// <summary>
        /// Delegate for ButtonClicked event.
        /// </summary>
        public delegate void ButtonClickedDelegate();

        /// <summary>
        /// Delegate for MouseEnter event.
        /// </summary>
        public delegate void MouseEnterDelegate();

        /// <summary>
        /// Delegate for MouseLeave event.
        /// </summary>
        public delegate void MouseLeaveDelegate();

        #endregion

        #region COM Events

        /// <summary>
        /// Fired when WebView2 is fully initialized and ready for use.
        /// </summary>
        public event ControlReadyDelegate ControlReady;

        /// <summary>
        /// Fired when an error occurs.
        /// </summary>
        public event ErrorOccurredDelegate ErrorOccurred;

        /// <summary>
        /// Fired when the button is clicked.
        /// </summary>
        public event ButtonClickedDelegate ButtonClicked;

        /// <summary>
        /// Fired when mouse enters the button.
        /// </summary>
        public new event MouseEnterDelegate MouseEnter;

        /// <summary>
        /// Fired when mouse leaves the button.
        /// </summary>
        public new event MouseLeaveDelegate MouseLeave;

        #endregion

        #region Constructor

        /// <summary>
        /// Constructor must be parameterless for COM.
        /// </summary>
        public ButtonCOMControl()
        {
            _isReady = false;
            _lastError = string.Empty;
            _isInitialized = false;

            Size = new Size(200, 50);
            DoubleBuffered = true;
        }

        /// <summary>
        /// Override OnHandleCreated to create WebView2 control.
        /// </summary>
        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);

            if (!DesignMode && !_isInitialized)
            {
                BackColor = Color.White;
                InitializeWebView2Async();
            }
        }

        #endregion

        #region WebView2 Initialization

        private async void InitializeWebView2Async()
        {
            try
            {
                if (_isInitialized)
                    return;

                _isInitialized = true;

                _webView = new WebView2
                {
                    Dock = DockStyle.Fill
                };

                var env = await CoreWebView2Environment.CreateAsync(null, null, null);
                await _webView.EnsureCoreWebView2Async(env);

                _webView.CoreWebView2.Settings.IsScriptEnabled = true;
                _webView.CoreWebView2.Settings.AreDefaultScriptDialogsEnabled = false;
                _webView.CoreWebView2.Settings.IsWebMessageEnabled = true;
                _webView.CoreWebView2.Settings.AreDevToolsEnabled = true;

                _webView.CoreWebView2.SetVirtualHostNameToFolderMapping(
                    "localapp.clarioncontrols",
                    System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "wwwroot"),
                    CoreWebView2HostResourceAccessKind.Allow);

                _hostObject = new ButtonCOMHostObject(this);
                _webView.CoreWebView2.AddHostObjectToScript("ButtonCOMHost", _hostObject);

                _webView.CoreWebView2.NavigationCompleted += CoreWebView2_NavigationCompleted;
                _webView.CoreWebView2.WebMessageReceived += CoreWebView2_WebMessageReceived;

                Controls.Add(_webView);

                // Navigate to button page
                _webView.CoreWebView2.Navigate("https://localapp.clarioncontrols/controls/buttoncom/index.html");
            }
            catch (Exception ex)
            {
                _lastError = $"WebView2 initialization failed: {ex.Message}";
                RaiseErrorOccurred(_lastError);
            }
        }

        #endregion

        #region WebView2 Event Handlers

        private void CoreWebView2_NavigationCompleted(object sender, CoreWebView2NavigationCompletedEventArgs e)
        {
            try
            {
                if (e.IsSuccess)
                {
                    _isReady = true;
                    // Apply initial appearance
                    UpdateAppearance();
                    RaiseControlReady();
                }
                else
                {
                    _lastError = $"Navigation failed with status: {e.WebErrorStatus}";
                    RaiseErrorOccurred(_lastError);
                }
            }
            catch { }
        }

        private void CoreWebView2_WebMessageReceived(object sender, CoreWebView2WebMessageReceivedEventArgs e)
        {
            try
            {
                string message = e.TryGetWebMessageAsString();
                HandleWebMessage(message);
            }
            catch (Exception ex)
            {
                SetError($"WebMessage error: {ex.Message}");
            }
        }

        #endregion

        #region Message Handling

        private class WebMessage
        {
            public string type { get; set; }
            public string error { get; set; }
        }

        internal void HandleWebMessage(string message)
        {
            try
            {
                if (string.IsNullOrEmpty(message))
                    return;

                var msg = JsonConvert.DeserializeObject<WebMessage>(message);
                if (msg == null) return;

                switch (msg.type ?? string.Empty)
                {
                    case "ready":
                        // JavaScript page is ready
                        break;
                    case "click":
                        HandleButtonClick();
                        break;
                    case "mouseenter":
                        HandleMouseEnter();
                        break;
                    case "mouseleave":
                        HandleMouseLeave();
                        break;
                    case "error":
                        SetError(msg.error ?? "Unknown error");
                        break;
                }
            }
            catch (Exception ex)
            {
                SetError($"Message parse error: {ex.Message}");
            }
        }

        internal void HandleButtonClick()
        {
            RaiseButtonClicked();
        }

        internal void HandleMouseEnter()
        {
            RaiseMouseEnter();
        }

        internal void HandleMouseLeave()
        {
            RaiseMouseLeave();
        }

        #endregion

        #region IButtonCOMControl Properties

        [ComVisible(true)]
        [Description("Gets whether WebView2 is ready")]
        public bool IsReady
        {
            get { return _isReady; }
        }

        [ComVisible(true)]
        [Description("Gets the last error message")]
        public string LastError
        {
            get { return _lastError ?? string.Empty; }
        }

        [ComVisible(true)]
        [Description("Gets or sets the button text")]
        public new string Text
        {
            get { return _text; }
            set
            {
                _text = value ?? string.Empty;
                if (_isReady) UpdateAppearance();
            }
        }

        [ComVisible(true)]
        [Description("Gets or sets the button background color")]
        public string BackgroundColor
        {
            get { return _backgroundColor; }
            set
            {
                _backgroundColor = value ?? "#3498db";
                if (_isReady) UpdateAppearance();
            }
        }

        [ComVisible(true)]
        [Description("Gets or sets the button text color")]
        public string TextColor
        {
            get { return _textColor; }
            set
            {
                _textColor = value ?? "#ffffff";
                if (_isReady) UpdateAppearance();
            }
        }

        [ComVisible(true)]
        [Description("Gets or sets the button hover color")]
        public string HoverColor
        {
            get { return _hoverColor; }
            set
            {
                _hoverColor = value ?? "#2980b9";
                if (_isReady) UpdateAppearance();
            }
        }

        [ComVisible(true)]
        [Description("Gets or sets the font size in pixels")]
        public int FontSize
        {
            get { return _fontSize; }
            set
            {
                _fontSize = value > 0 ? value : 16;
                if (_isReady) UpdateAppearance();
            }
        }

        [ComVisible(true)]
        [Description("Gets or sets the font family")]
        public string FontFamily
        {
            get { return _fontFamily; }
            set
            {
                _fontFamily = value ?? "Segoe UI, Arial, sans-serif";
                if (_isReady) UpdateAppearance();
            }
        }

        [ComVisible(true)]
        [Description("Gets or sets the border radius in pixels")]
        public int BorderRadius
        {
            get { return _borderRadius; }
            set
            {
                _borderRadius = value >= 0 ? value : 0;
                if (_isReady) UpdateAppearance();
            }
        }

        [ComVisible(true)]
        [Description("Gets or sets whether the button is enabled")]
        public new bool Enabled
        {
            get { return _enabled; }
            set
            {
                _enabled = value;
                if (_isReady) UpdateAppearance();
            }
        }

        #endregion

        #region IButtonCOMControl Methods

        [ComVisible(true)]
        [Description("Updates the button appearance")]
        public void UpdateAppearance()
        {
            try
            {
                if (!_isReady || _webView == null)
                    return;

                var config = new
                {
                    text = _text,
                    backgroundColor = _backgroundColor,
                    textColor = _textColor,
                    hoverColor = _hoverColor,
                    fontSize = _fontSize,
                    fontFamily = _fontFamily,
                    borderRadius = _borderRadius,
                    enabled = _enabled
                };

                string json = JsonConvert.SerializeObject(config);
                string script = $"if (typeof updateButton === 'function') updateButton({json});";
                _webView.CoreWebView2.ExecuteScriptAsync(script);
            }
            catch (Exception ex)
            {
                SetError($"UpdateAppearance error: {ex.Message}");
            }
        }

        [ComVisible(true)]
        [Description("Shows control name and version information")]
        public void About()
        {
            try
            {
                var assembly = System.Reflection.Assembly.GetExecutingAssembly();
                var name = assembly.GetName().Name;
                var version = assembly.GetName().Version;
                var versionStr = $"{version.Major}.{version.Minor}.{version.Build}";

                MessageBox.Show(
                    $"{name}\nVersion: {versionStr}\nWebView2 Runtime: {CoreWebView2Environment.GetAvailableBrowserVersionString()}",
                    "About",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch { }
        }

        #endregion

        #region Helper Methods

        internal void SetError(string error)
        {
            _lastError = error ?? string.Empty;
            RaiseErrorOccurred(_lastError);
        }

        #endregion

        #region Event Raising Methods

        private void RaiseControlReady()
        {
            if (ControlReady != null)
            {
                try { ControlReady(); }
                catch { }
            }
        }

        private void RaiseErrorOccurred(string errorMessage)
        {
            if (ErrorOccurred != null)
            {
                try { ErrorOccurred(errorMessage ?? string.Empty); }
                catch { }
            }
        }

        private void RaiseButtonClicked()
        {
            if (ButtonClicked != null)
            {
                try { ButtonClicked(); }
                catch { }
            }
        }

        private void RaiseMouseEnter()
        {
            if (MouseEnter != null)
            {
                try { MouseEnter(); }
                catch { }
            }
        }

        private void RaiseMouseLeave()
        {
            if (MouseLeave != null)
            {
                try { MouseLeave(); }
                catch { }
            }
        }

        #endregion

        #region Cleanup

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (_webView != null)
                {
                    _webView.Dispose();
                    _webView = null;
                }
            }

            base.Dispose(disposing);
        }

        #endregion
    }
}
