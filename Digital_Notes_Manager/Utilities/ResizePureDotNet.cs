using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Digital_Notes_Manager.Utilities
{
    internal static class ResizePureDotNet
    {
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




      
        // The same Abouve but with no win (pure .net);
        public static bool resizing = false;
        public static Point lastPoint;
        public static int resizeBorder = 10;



        public static void MouseDown(MouseEventArgs e, Form form)
        {
            if (e.Button == MouseButtons.Left && e.X >= form.Width - resizeBorder && e.Y >= form.Height - resizeBorder)
            {
                resizing = true;
                lastPoint = e.Location;
            }
        }

        internal static void OnMouseMove(MouseEventArgs e , Form form)
        {
            if (e.X >= form.Width - resizeBorder && e.Y >= form.Height - resizeBorder)
                form.Cursor = Cursors.SizeNWSE;
            else
                form.Cursor = Cursors.Default;

            if (resizing)
            {
                form.Width += e.X - lastPoint.X;
                form.Height += e.Y - lastPoint.Y;
            }
        }

        public static void OnMouseUp(MouseEventArgs e)
        {
            resizing = false;
        }

    }
}