using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using Microsoft.Web.WebView2.Core;
using Microsoft.Win32;

using Newtonsoft.Json;

using TypistEngine.Codebase.Constants;
using TypistEngine.Codebase.Contract;
using TypistEngine.Codebase.Repository;
using TypistEngine.Codebase.Service;

namespace TypistEngine {
    public partial class Form1 : Form, IRoundFormHost {
        private bool lastNavigationSuccess = false;
        private RoundFormService uiService;
        private Color defaultBorderColor { get; set; } = Colors.bgColor;

        private string injectButtons = @"
const controlsDiv = document.querySelector('.controls');
if (controlsDiv) {
    const extraRow = document.createElement('div');
    extraRow.className = 'extra-controls';
    extraRow.style.display = 'flex';
    extraRow.style.gap = '10px';
    extraRow.style.justifyContent = 'center';
    extraRow.style.flexWrap = 'wrap';
    extraRow.style.marginTop = '6px';

    const broadcastButton = document.createElement('button');
    broadcastButton.id = 'broadcastButton';
    broadcastButton.className = 'control';
    broadcastButton.title = 'Broadcasts input';
    broadcastButton.innerHTML = '<i class=""fa fa-wifi""></i><span class=""label"">Send</span>';

    const topmostToggleButton = document.createElement('button');
    topmostToggleButton.id = 'topmostToggleButton';
    topmostToggleButton.className = 'append-btn';
    topmostToggleButton.title = 'Toggle always on top';
    topmostToggleButton.innerHTML = '<i class=""fa fa-thumbtack""></i>';

    const borderToggleButton = document.createElement('button');
    borderToggleButton.id = 'borderToggleButton';
    borderToggleButton.className = 'append-btn';
    borderToggleButton.title = 'Toggle window border';
    borderToggleButton.innerHTML = '<i class=""fa fa-desktop""></i>';

    extraRow.appendChild(broadcastButton);
    extraRow.appendChild(topmostToggleButton);
    extraRow.appendChild(borderToggleButton);
    controlsDiv.insertAdjacentElement('afterend', extraRow);

    broadcastButton.addEventListener('click', () => {
        if (window.chrome && window.chrome.webview)
            window.chrome.webview.postMessage('broadcastClicked');
    });

    topmostToggleButton.addEventListener('click', () => {
        if (window.chrome && window.chrome.webview)
            window.chrome.webview.postMessage('topmostToggleClicked');
    });

    borderToggleButton.addEventListener('click', () => {
        if (window.chrome && window.chrome.webview)
            window.chrome.webview.postMessage('borderToggleClicked');
    });
}

// === Embedded broadcastContent ===
window.broadcastContent = async function(content) {
    if (!content) {
        // silently ignore or small blink animation
        const btn = document.getElementById('broadcastButton');
        if (btn) {
            btn.classList.add('blink');
            setTimeout(() => btn.classList.remove('blink'), 600);
        }
        return;
    }

    const btn = document.getElementById('broadcastButton');
    if (btn) {
        btn.disabled = true;
        btn.innerHTML = '<i class=""fa fa-spinner fa-spin""></i><span class=""label"">Sending...</span>';
    }
    
    try {

        //do something, so it doesn't say Failed...

        // ✅ subtle visual feedback
        if (btn) {
            btn.innerHTML = '<i class=""fa fa-check""></i><span class=""label"">Sent</span>';
            setTimeout(() => {
                btn.innerHTML = '<i class=""fa fa-wifi""></i><span class=""label"">Send</span>';
                btn.disabled = false;
            }, 1500);
        }
        return text;

    } catch (err) {
        console.error('Send error:', err);

        // revert with failure indication
        if (btn) {
            btn.innerHTML = '<i class=""fa fa-exclamation-triangle""></i><span class=""label"">Failed</span>';
            setTimeout(() => {
                btn.innerHTML = '<i class=""fa fa-wifi""></i><span class=""label"">Send</span>';
                btn.disabled = false;
            }, 2000);
        }
        return null;
    }
};

// optional blink style for empty send click
const style = document.createElement('style');
style.textContent = `
@media(max-width:480px) {
    .extra-controls {
        flex-direction: column;
        gap: 8px;
    }
    #broadcastButton, #topmostToggleButton, #borderToggleButton {
        width: 100%;
        min-width: unset;
    }
}
.blink {
    animation: blinkAnim 0.3s linear 2;
}
@keyframes blinkAnim {
    50% { opacity: 0.3; }
}`;
document.head.appendChild(style);
";


        public Form1()
        {
            InitializeComponent();

            Load += Form1_Load;

            Size = new Size(432, 456);

            uiService = ServiceFactory.Instance.createUiService(this, 20, defaultBorderColor);

            uiService.EnableRoundedEdges(defaultBorderColor);

            this.MouseMove += uiService.HandleMouseMove;
            this.Paint += (s, e) => uiService.DrawBorder(e);
        }
        private async void Form1_Load(object sender, EventArgs e)
        {            
            uiService.PositionHostAtStartup(this);

            BackColor = defaultBorderColor;

            //injectButtons = File.ReadAllText(Path.GetDirectoryName(Application.ExecutablePath) + @"\Scripts\js_script.txt");

            await WebView21.EnsureCoreWebView2Async(null);

            WebView21.CoreWebView2.WebMessageReceived += OnWebMessageReceived;
            WebView21.CoreWebView2.DOMContentLoaded += OnDomLoaded;
            WebView21.CoreWebView2.NavigationCompleted += OnNavigationCompleted;

            WebView21.Source = new Uri("https://tundeadetunji2017.bsite.net/typist/typist.html");
        }

        private async void OnDomLoaded(object sender, CoreWebView2DOMContentLoadedEventArgs e)
        {
            if (!lastNavigationSuccess)
                return; // skip injection on fallback or error pages

            // Disable scrollbars
            await WebView21.ExecuteScriptAsync("document.body.style.overflow='hidden';");
            await WebView21.ExecuteScriptAsync(injectButtons);
        }

        private async void OnNavigationCompleted(object sender, CoreWebView2NavigationCompletedEventArgs e)
        {
            lastNavigationSuccess = e.IsSuccess;

            if (!e.IsSuccess) {
                string reason = e.WebErrorStatus.ToString();

                WebView21.NavigateToString(@"
            <html><body style='font-family:sans-serif;text-align:center;padding:2em;'>
                <h2>Unable to reach site</h2>
                <p>Check your internet connection or try again later.</p>
            </body></html>");
            }

            // Run injection here instead
            await WebView21.ExecuteScriptAsync(injectButtons);
        }

        private void OnWebMessageReceived(object sender, CoreWebView2WebMessageReceivedEventArgs e)
        {
            string msg = e.TryGetWebMessageAsString();

            switch (msg) {
                case "broadcastClicked":
                    sendBroadcast();
                    break;

                case "topmostToggleClicked":
                    toggleTopMost();
                    break;

                case "borderToggleClicked":
                    toggleBorderStyle();
                    break;
            }
        }

        private void toggleBorderStyle()
        {
            if (FormBorderStyle == FormBorderStyle.None) {
                FormBorderStyle = FormBorderStyle.Sizable;
                uiService.DisableRoundedEdges();
                return;
            }
            FormBorderStyle = FormBorderStyle.None;
            uiService.EnableRoundedEdges(defaultBorderColor);
        }

        private void toggleTopMost()
        {
            TopMost = !TopMost;
        }

        private async void sendBroadcast()
        {
            //reads the content of the textarea
            string js = "document.getElementById('display')?.textContent || '';";
            string raw = await WebView21.ExecuteScriptAsync(js);
            string content = JsonConvert.DeserializeObject<string>(raw);

            // Call broadcastContent(content) inside the loaded page
            string broadcastCall = $"broadcastContent({JsonConvert.SerializeObject(content)});";
            await WebView21.ExecuteScriptAsync(broadcastCall);
        }

        private void fadeInTimer_Tick(object sender, EventArgs e)
        {
            if (Opacity >= 1) {
                fadeInTimer.Enabled = false;
                Opacity = 1;
                return;
            }
            Opacity += 0.1;
        }

        private void taskManagerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Process.Start("taskmgr");
        }

        private void showToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (WindowState != FormWindowState.Minimized)
                return;

            WindowState = FormWindowState.Normal;
            Opacity = 0;
            Show();
            fadeInTimer.Enabled = true;
        }

        private bool shouldExit = false;

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!shouldExit) {
                e.Cancel = true;
                Hide();
                WindowState = FormWindowState.Minimized;
            }
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            shouldExit = true;
            Application.Exit();
        }
    }
}