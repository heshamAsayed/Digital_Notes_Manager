using Digital_Notes_Manager.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Digital_Notes_Manager
{
    public partial class MaInForm : Form
    {
        public static Panel PanelForm;

        public MaInForm()
        {
            InitializeComponent();
            btnClose.Click += btnClose_Click;
            btnMinimize.Click += btnMinimize_Click;
            btnMaximize.Click += btnMaximize_Click;
            PanelForm = PanelForms;
            this.Load += MaInForm_Load;
            TitleBar.Height = 35;
            ResizeClass.ResizeForm(this, TitleBar);
            this.FormBorderStyle = FormBorderStyle.None;
            PanelForms.Paint += (s, e) => ResizeClass.OnPaint(e, PanelForms,10);

            this.Load += (s, e) => ResizeClass.Border_Form(this,40);           
        }

        private void btnMaximize_Click(object sender, EventArgs e)
        {
            if (WindowState == FormWindowState.Maximized)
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

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void MaInForm_Load(object sender, EventArgs e)
        {
            LoginForm login = new LoginForm();
            login.Dock = DockStyle.Fill;
            login.TopLevel = false;
            PanelForms.Controls.Clear();
            PanelForms.Controls.Add(login);
            login.Show();
        }



        //protected override void OnPaint(PaintEventArgs e)
        //{
        //    base.OnPaint(e);
        //    using (Pen pen = new Pen(Color.SteelBlue, 2))
        //    {
        //        e.Graphics.DrawRectangle(pen, 0, 0, this.Width - 1, this.Height - 1);
        //    }
        //}





        //Point lastPoint;

        //private void TitleBar_MouseDown(object sender, MouseEventArgs e)
        //{
        //    lastPoint = e.Location;
        //}

        //private void TitleBar_MouseMove(object sender, MouseEventArgs e)
        //{
        //    if (e.Button == MouseButtons.Left)
        //    {
        //        this.Left += e.X - lastPoint.X;
        //        this.Top += e.Y - lastPoint.Y;
        //    }
        //}


    }
}
