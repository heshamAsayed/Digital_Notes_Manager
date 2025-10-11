using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DigitalNotesManager.Utilities
{
    internal static class ResizeClass
    {
  
        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HTCAPTION = 0x2;

        public static void Win_MouseDown(object sender, MouseEventArgs e,Form form)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(form.Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0);
            }
        }

        public static Point locationMouse;
        public static void NoWin_MouseDown(object sender, MouseEventArgs e)
        {
            locationMouse = e.Location;
        }

        public static void Form_MouseMove(object sender, MouseEventArgs e, Form form)
        {
            if (e.Button == MouseButtons.Left)
            {
                form.Left += e.X - locationMouse.X;
                form.Top += e.Y - locationMouse.Y;
            }

        }




        public static void ResizeForm(Form form, Panel panel)
        {

            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                //form.MouseDown += Win_MouseDown;
                panel.MouseDown += (s, e) =>Win_MouseDown(s, e, form);
            }
            else
            {
                panel.MouseDown += NoWin_MouseDown;
                panel.MouseMove += (s, e) => Form_MouseMove(s, e, form);
            }

        }

    }
}