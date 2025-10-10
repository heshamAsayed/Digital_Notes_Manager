//using System;
//using System.Collections.Generic;
//using System.Drawing;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using System.Windows.Forms;

//namespace DigitalNotesManager.Utilities
//{
//    internal static class Helper
//    {
//        private static void Form_Resize(this Form form,Panel panel1, PictureBox pictureBox1,Button btnRegister)
//        {
//            //FormLogin.Left = panel1.Width + (this.Width / 2);// - FormLogin.Width ;
//            //FormLogin.Top = (this.Height - FormLogin.Height) / 2;
//            panel1.Width = form.Width / 3;
//            pictureBox1.Width = panel1.Width;
//            btnRegister.Left = (panel1.Width - btnRegister.Width) / 2;
//            if (form.WindowState == FormWindowState.Maximized)
//            {
//                // the 3 is under the test for edit the panel1.Width to dynamic value
//                FormLogin.Left = (form.Width - FormLogin.Width) / 3 + panel1.Width;
//                FormLogin.Top = (panel1.Height - FormLogin.Height) / 2;// + panel1.Height;
//                //FormLogin.Top = Screen.PrimaryScreen.WorkingArea.Height / 2 - this.Height / 2;
//            }
//            else
//            {
//                //FormLogin.Left = this.ClientSize.Width / 2 - FormLogin.Width / 2;
//                FormLogin.Left = panel1.Width + form.Width / 10;
//                FormLogin.Top = form.ClientSize.Height / 2 - FormLogin.Height / 2;
//            }
//            //FormLogin.Location = new Point(
//            //    this.Width  -this.Width/2 ,
//            //    Screen.PrimaryScreen.WorkingArea.Height / 2 - this.Height / 2);

//        }


//        //protected override void OnPaint(PaintEventArgs e)
//        //{
//        //    base.OnPaint(e);
//        //    using (Pen pen = new Pen(Color.SteelBlue, 2))
//        //    {
//        //        e.Graphics.DrawRectangle(pen, 0, 0, this.Width - 1, this.Height - 1);
//        //    }
//        //}
//        Point lastPoint;

//        private void TitleBar_MouseDown(object sender, MouseEventArgs e)
//        {
//            lastPoint = e.Location;
//        }

//        private void TitleBar_MouseMove(object sender, MouseEventArgs e)
//        {
//            if (e.Button == MouseButtons.Left)
//            {
//                this.Left += e.X - lastPoint.X;
//                this.Top += e.Y - lastPoint.Y;
//            }
//        }

//    }
//}
