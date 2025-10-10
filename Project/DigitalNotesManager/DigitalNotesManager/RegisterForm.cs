using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace DigitalNotesManager
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            LoginForm form = new LoginForm();
            form.WindowState = this.WindowState;
            form.Show();
            this.Close();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnMaximize_Click(object sender, EventArgs e)
        {
            if(this.WindowState == FormWindowState.Normal)
            {
                this.WindowState = FormWindowState.Maximized;
            }
            else
            {
                this.WindowState = FormWindowState.Normal;
            }
        }

        private void btnMinimize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void LoginForm_Resize(object sender, EventArgs e)
        {
            panel1.Width = this.Width / 3;
            pictureBox1.Width = panel1.Width;
            btnRegister.Left = (panel1.Width - btnRegister.Width) / 2;
            if (this.WindowState == FormWindowState.Maximized)
            {
                // the 3 is under the test for edit the panel1.Width to dynamic value
                FormLogin.Left = (this.Width - FormLogin.Width) / 3 + panel1.Width;
                FormLogin.Top = (panel1.Height - FormLogin.Height) / 2;// + panel1.Height;
                //FormLogin.Top = Screen.PrimaryScreen.WorkingArea.Height / 2 - this.Height / 2;
            }
            else
            {
                //FormLogin.Left = this.ClientSize.Width / 2 - FormLogin.Width / 2;
                FormLogin.Left = panel1.Width + this.Width / 10;
                FormLogin.Top = this.ClientSize.Height / 2 - FormLogin.Height / 2;
            }
        }

    }
}
