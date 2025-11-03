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
    internal class ResizeClass
    {
        public static void ResizeForm(Form form, Panel panel)
        {

            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                //form.MouseDown += Win_MouseDown;
                panel.MouseDown += (s, e) => ResizeWinApi.Win_MouseDown(s, e, form);
                form.Resize += (s, e) => ResizeWinApi.WndProc(Message.Create(form.Handle, ResizeWinApi.WM_NCHITTEST, IntPtr.Zero, IntPtr.Zero), form);

            }
            else
            {
                panel.MouseDown += ResizePureDotNet.NoWin_MouseDown;
                panel.MouseMove += (s, e) => ResizePureDotNet.Form_MouseMove(s, e, form);
                form.MouseMove += (s, e) => ResizePureDotNet.OnMouseMove(e, form);
                form.MouseUp += (s, e) => ResizePureDotNet.OnMouseUp(e);

            }
            form.Paint += (s, e) => OnPaint(e, panel, 10);


        }



        internal static void OnPaint(PaintEventArgs e, Panel form, int borderWidth)
        {
            //using (var pen = new Pen(borderColor, borderWidth))
            //{
            //Color borderColor = Color.FromArgb(200, 200, 200);
            Color borderColor = Color.Red;
            Pen pen = new Pen(borderColor, borderWidth);
            pen.Alignment = System.Drawing.Drawing2D.PenAlignment.Inset;
            var rect = form.ClientRectangle;
            // نصغر المستطيل عشان الخط ما يطلعش بره
            rect.Inflate(-borderWidth / 2, -borderWidth / 2);
            e.Graphics.DrawRectangle(pen, rect);
            //}
        }



        //public static void Border_Form(object? sender,EventArgs e)
        public static void Border_Form(Control control, int _radius)
        {
            int radius = _radius;                         
            GraphicsPath path = new GraphicsPath();
            path.StartFigure();
            path.AddArc(new Rectangle(0, 0, radius, radius), 180, 90); 
            path.AddArc(new Rectangle(control.Width - radius, 0, radius, radius), 270, 90); 
            path.AddArc(new Rectangle(control.Width - radius, control.Height - radius, radius, radius), 0, 90); 
            path.AddArc(new Rectangle(0, control.Height - radius, radius, radius), 90, 90); 
            path.CloseFigure();
            control.Region = new Region(path);
        }
    }
}
