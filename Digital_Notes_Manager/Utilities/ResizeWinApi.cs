using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Digital_Notes_Manager.Utilities
{
    internal class ResizeWinApi
    {
        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HTCAPTION = 0x2;

        public static void Win_MouseDown(object sender, MouseEventArgs e, Form form)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(form.Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0);
            }
        }






        // To Go Resize the form with round corners
        public const int WM_NCHITTEST = 0x84;
        public const int HTLEFT = 10;
        public const int HTRIGHT = 11;
        public const int HTTOP = 12;
        public const int HTTOPLEFT = 13;
        public const int HTTOPRIGHT = 14;
        public const int HTBOTTOM = 15;
        public const int HTBOTTOMLEFT = 16;
        public const int HTBOTTOMRIGHT = 17;
        public const int RESIZE_BORDER = 10;
        public static void WndProc(Message m, Form form)
        {
            if (m.Msg == WM_NCHITTEST)
            {
                var cursor = form.PointToClient(Cursor.Position);
                if (cursor.X <= RESIZE_BORDER && cursor.Y <= RESIZE_BORDER)
                    m.Result = (IntPtr)HTTOPLEFT;
                else if (cursor.X >= form.Width - RESIZE_BORDER && cursor.Y <= RESIZE_BORDER)
                    m.Result = (IntPtr)HTTOPRIGHT;
                else if (cursor.X <= RESIZE_BORDER && cursor.Y >= form.Height - RESIZE_BORDER)
                    m.Result = (IntPtr)HTBOTTOMLEFT;
                else if (cursor.X >= form.Width - RESIZE_BORDER && cursor.Y >= form.Height - RESIZE_BORDER)
                    m.Result = (IntPtr)HTBOTTOMRIGHT;
                else if (cursor.X <= RESIZE_BORDER)
                    m.Result = (IntPtr)HTLEFT;
                else if (cursor.X >= form.Width - RESIZE_BORDER)
                    m.Result = (IntPtr)HTRIGHT;
                else if (cursor.Y <= RESIZE_BORDER)
                    m.Result = (IntPtr)HTTOP;
                else if (cursor.Y >= form.Height - RESIZE_BORDER)
                    m.Result = (IntPtr)HTBOTTOM;
            }
        }




    }
}
