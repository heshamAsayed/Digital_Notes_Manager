using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;
//using System.Runtime.InteropServices;

namespace DigitalNotesManager
{
    public partial class LoginForm : Form
    {
    public LoginForm()
        {
            InitializeComponent();
            TitleBar.MouseDown += TitleBar_MouseDown;
            TitleBar.MouseMove += TitleBar_MouseMove;
            TitleBar.DoubleClick += btnMaximize_Click;

        }





        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            RegisterForm form = new RegisterForm();
            form.WindowState = this.WindowState;
            form.Show();
            this.Hide();
        }

        private void btnMaximize_Click(object sender, EventArgs e)
        {
            if(WindowState == FormWindowState.Maximized)
            {
                WindowState = FormWindowState.Normal;
            }
            else
            {
                WindowState = FormWindowState.Maximized;
            }
        }

        private void btnMinimize_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }

        private void btnClose_Click_1(object sender, EventArgs e)
        {
            Close();
        }

        private void LoginForm_Resize(object sender, EventArgs e)
        {
            //FormLogin.Left = panel1.Width + (this.Width / 2);// - FormLogin.Width ;
            //FormLogin.Top = (this.Height - FormLogin.Height) / 2;
            panel1.Width = this.Width /3;
            pictureBox1.Width = panel1.Width;  
            btnRegister.Left = (panel1.Width-btnRegister.Width)/2 ;
            if (this.WindowState == FormWindowState.Maximized)
            {
                // the 3 is under the test for edit the panel1.Width to dynamic value
                FormLogin.Left = (this.Width - FormLogin.Width)/3 + panel1.Width ;
                FormLogin.Top = (panel1.Height - FormLogin.Height) / 2;// + panel1.Height;
                //FormLogin.Top = Screen.PrimaryScreen.WorkingArea.Height / 2 - this.Height / 2;
            }
            else
            {
                //FormLogin.Left = this.ClientSize.Width / 2 - FormLogin.Width / 2;
                FormLogin.Left = panel1.Width + this.Width / 10;
                FormLogin.Top = this.ClientSize.Height / 2 - FormLogin.Height / 2;
            }
            //FormLogin.Location = new Point(
            //    this.Width  -this.Width/2 ,
            //    Screen.PrimaryScreen.WorkingArea.Height / 2 - this.Height / 2);

        }


        //protected override void OnPaint(PaintEventArgs e)
        //{
        //    base.OnPaint(e);
        //    using (Pen pen = new Pen(Color.SteelBlue, 2))
        //    {
        //        e.Graphics.DrawRectangle(pen, 0, 0, this.Width - 1, this.Height - 1);
        //    }
        //}
        Point lastPoint;
        
        private void TitleBar_MouseDown(object sender, MouseEventArgs e)
        {
            lastPoint = e.Location;
        }

        private void TitleBar_MouseMove(object sender, MouseEventArgs e)
        {
            if(e.Button == MouseButtons.Left)
            {
                this.Left += e.X - lastPoint.X;
                this.Top += e.Y - lastPoint.Y;
            }
        }

    }
}
