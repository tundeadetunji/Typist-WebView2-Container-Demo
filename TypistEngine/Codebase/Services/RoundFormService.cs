using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using TypistEngine.Codebase.Constants;
using TypistEngine.Codebase.Contract;

namespace TypistEngine.Codebase.Service {
    public class RoundFormService {
        private readonly IRoundFormHost _host;
        private readonly int _cornerRadius;
        private Color _borderColor;
        private bool _isFrameless;

        public Color defaultBorderColor { get; private set; } = Colors.bgColor;

        public RoundFormService(IRoundFormHost host, int cornerRadius = 20, Color? borderColor = null)
        {
            _host = host;
            _cornerRadius = cornerRadius;
            _borderColor = borderColor ?? defaultBorderColor;
        }

        [DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        private static extern IntPtr CreateRoundRectRgn(
            int nLeftRect,
            int nTopRect,
            int nRightRect,
            int nBottomRect,
            int nWidthEllipse,
            int nHeightEllipse);

        [DllImport("User32.dll")]
        private static extern bool ReleaseCapture();

        [DllImport("User32.dll")]
        private static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HTCAPTION = 2;

        public void EnableRoundedEdges(Color? borderColor = null)
        {
            _isFrameless = true;
            if (borderColor.HasValue)
                _borderColor = borderColor.Value;

            Form form = (Form) _host;
            IntPtr region = CreateRoundRectRgn(0, 0, _host.Width, _host.Height, _cornerRadius, _cornerRadius);
            System.Drawing.Region rgn = System.Drawing.Region.FromHrgn(region);
            form.Region = rgn;
            form.AllowTransparency = true;

            _host.Invalidate();
        }

        public void DisableRoundedEdges()
        {
            _isFrameless = false;
            Form form = (Form) _host;
            form.Region = null;
            _host.Invalidate();
        }

        public void HandleMouseMove(object sender, MouseEventArgs e)
        {
            if (!_isFrameless)
                return;

            if (e.Button == MouseButtons.Left) {
                ReleaseCapture();
                SendMessage(_host.Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0);
            }
        }

        public void DrawBorder(PaintEventArgs e)
        {
            if (!_isFrameless)
                return;

            Form form = (Form) _host;

            using (Pen pen = new Pen(_borderColor, 2)) {
                Rectangle rect = new Rectangle(1, 1, _host.Width - 2, _host.Height - 2);
                e.Graphics.DrawRectangle(pen, rect);
            }
        }

        // === New utility method ===
        public void PositionHostAtStartup(IRoundFormHost host)
        {
            if (host is Form form) {
                var screen = Screen.PrimaryScreen.WorkingArea;

                int margin = 50;
                Form _host = (Form) host;

                _host.Left = screen.Width - margin - host.Width;
                _host.Top = margin;
            }
        }


    }
}
