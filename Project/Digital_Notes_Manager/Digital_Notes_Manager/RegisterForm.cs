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

namespace Digital_Notes_Manager
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
            lblImage.LinkClicked += ImageUpload_Click;
            txtImageFile.Click += ImageUpload_Click;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            LoginForm form = new LoginForm();
            form.Dock = DockStyle.Fill;
            form.TopLevel = false;
            MaInForm.PanelForm.Controls.Clear();
            MaInForm.PanelForm.Controls.Add(form);
            form.Show();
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

        private void linkLabel5_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            txtEmail.Focus();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            txtName.Focus();
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            txtPaswd.Focus();
        }

        private void linkLabel6_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            txtPhone.Focus();
        }



        private string ImgaePath;
        private void ImageUpload_Click(object sender, EventArgs e)
        {
            OpenFileDialogRegister.Title = "Select Profile Picture";
            OpenFileDialogRegister.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif;*.tiff;*.tif;*.webp;*.ico";
            //OpenFileDialogRegister.ShowDialog()

            if (OpenFileDialogRegister.ShowDialog() == DialogResult.OK)
            {
                ImgaePath = OpenFileDialogRegister.FileName;
                txtImageFile.Text = ImgaePath.Split($"\\").Last();
            }
        }


    }
}
